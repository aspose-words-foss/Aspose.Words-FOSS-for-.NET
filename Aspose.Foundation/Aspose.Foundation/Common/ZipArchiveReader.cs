// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using Aspose.JavaAttributes;

namespace Aspose.Common
{
    /// <summary>
    /// Reads a ZIP archive: the central directory first, then the entries in the order the directory lists them.
    /// </summary>
    /// <remarks>
    /// The archive starts at the position the stream has when the reader is created. Entries may be stored or deflated,
    /// and may be encrypted with the traditional PKWARE encryption (ZipCrypto). ZIP64 archives are read; other compression
    /// methods and other kinds of encryption are reported as <see cref="ZipException"/> when such an entry is extracted.
    /// The reader does not own the stream.
    /// </remarks>
    [JavaDelete("java.util.zip is used instead.")]
    internal sealed class ZipArchiveReader
    {
        internal ZipArchiveReader(Stream stream, string password)
        {
            if (!stream.CanSeek)
                throw new ZipException("A seekable stream is required to read a ZIP archive.");

            mStream = stream;
            mOrigin = stream.Position;
            mPassword = password;
            mEntries = ReadCentralDirectory();
        }

        internal IList<ZipArchiveEntry> Entries
        {
            get { return mEntries; }
        }

        /// <summary>
        /// Returns the compressed data of the entry as stored in the archive, decrypted if the entry is encrypted.
        /// </summary>
        internal byte[] ReadCompressedBytes(ZipArchiveEntry entry)
        {
            long dataPosition = FindDataPosition(entry);
            byte[] data = ReadExactly(dataPosition, entry.CompressedSize);

            if (entry.IsEncrypted)
            {
                if ((entry.Flags & FlagStrongEncryption) != 0 || entry.CompressionMethod == MethodAes)
                    throw new ZipException("The ZIP entry uses an unsupported kind of encryption.");
                if (mPassword == null)
                    throw new ZipException("The ZIP entry is encrypted and no password was given.");

                data = ZipCrypto.Decrypt(data, mPassword, entry.CrcCheckByte);
            }

            return data;
        }

        /// <summary>
        /// Writes the decompressed content of the entry into the stream and verifies its CRC.
        /// </summary>
        internal void Extract(ZipArchiveEntry entry, Stream output)
        {
            byte[] compressed = ReadCompressedBytes(entry);
            uint crc;
            using (Stream input = ZipDeflate.OpenDecompressed(new MemoryStream(compressed, false), entry.CompressionMethod))
            {
                crc = ZipDeflate.CopyWithCrc(input, output);
            }
            if (crc != entry.Crc32)
                throw new ZipException("CRC error: the ZIP entry appears to be corrupted.");
        }

        private byte[] ReadExactly(long position, long count)
        {
            if ((count < 0) || (count > int.MaxValue))
                throw new ZipException("The ZIP entry is too large.");

            mStream.Position = mOrigin + position;
            byte[] data = new byte[(int)count];
            int read = 0;
            while (read < data.Length)
            {
                int n = mStream.Read(data, read, data.Length - read);
                if (n <= 0)
                    throw new ZipException("Unexpected end of the ZIP archive.");
                read += n;
            }
            return data;
        }

        /// <summary>
        /// Locates the entry data after its local header. The local header is read because its name and extra field
        /// may differ in length from those in the central directory.
        /// </summary>
        private long FindDataPosition(ZipArchiveEntry entry)
        {
            byte[] header = ReadExactly(entry.LocalHeaderOffset, LocalHeaderSize);
            if (ReadUInt32(header, 0) != LocalHeaderSignature)
                throw new ZipException("Bad local file header in the ZIP archive.");

            int nameLength = ReadUInt16(header, 26);
            int extraLength = ReadUInt16(header, 28);
            return entry.LocalHeaderOffset + LocalHeaderSize + nameLength + extraLength;
        }

        private List<ZipArchiveEntry> ReadCentralDirectory()
        {
            long length = mStream.Length - mOrigin;
            long eocdPosition = FindEndOfCentralDirectory(length);
            byte[] eocd = ReadExactly(eocdPosition, EocdSize);

            long entryCount = ReadUInt16(eocd, 10);
            long directorySize = ReadUInt32(eocd, 12);
            long directoryOffset = ReadUInt32(eocd, 16);

            // ZIP64: the record before the end of central directory locates the real values.
            if ((entryCount == 0xFFFF) || (directorySize == 0xFFFFFFFFL) || (directoryOffset == 0xFFFFFFFFL))
            {
                if (eocdPosition >= Zip64LocatorSize)
                {
                    byte[] locator = ReadExactly(eocdPosition - Zip64LocatorSize, Zip64LocatorSize);
                    if (ReadUInt32(locator, 0) == Zip64LocatorSignature)
                    {
                        long zip64EocdPosition = ReadInt64(locator, 8);
                        byte[] zip64Eocd = ReadExactly(zip64EocdPosition, Zip64EocdSize);
                        if (ReadUInt32(zip64Eocd, 0) != Zip64EocdSignature)
                            throw new ZipException("Bad ZIP64 end of central directory record.");
                        entryCount = ReadInt64(zip64Eocd, 32);
                        directorySize = ReadInt64(zip64Eocd, 40);
                        directoryOffset = ReadInt64(zip64Eocd, 48);
                    }
                }
            }

            byte[] directory = ReadExactly(directoryOffset, directorySize);
            List<ZipArchiveEntry> entries = new List<ZipArchiveEntry>();
            int pos = 0;
            for (long i = 0; i < entryCount; i++)
            {
                if ((pos + CentralHeaderSize > directory.Length) || (ReadUInt32(directory, pos) != CentralHeaderSignature))
                    throw new ZipException("Bad central directory in the ZIP archive.");

                ZipArchiveEntry entry = new ZipArchiveEntry();
                entry.Flags = ReadUInt16(directory, pos + 8);
                entry.CompressionMethod = ReadUInt16(directory, pos + 10);
                entry.DosTime = ReadUInt16(directory, pos + 12);
                entry.DosDate = ReadUInt16(directory, pos + 14);
                entry.Crc32 = ReadUInt32(directory, pos + 16);
                entry.CompressedSize = ReadUInt32(directory, pos + 20);
                entry.UncompressedSize = ReadUInt32(directory, pos + 24);
                int nameLength = ReadUInt16(directory, pos + 28);
                int extraLength = ReadUInt16(directory, pos + 30);
                int commentLength = ReadUInt16(directory, pos + 32);
                entry.LocalHeaderOffset = ReadUInt32(directory, pos + 42);

                bool utf8 = (entry.Flags & FlagUtf8) != 0;
                entry.Name = (utf8 ? Encoding.UTF8 : gDosEncoding).GetString(directory, pos + CentralHeaderSize, nameLength);

                ReadZip64Extra(entry, directory, pos + CentralHeaderSize + nameLength, extraLength);

                entries.Add(entry);
                pos += CentralHeaderSize + nameLength + extraLength + commentLength;
            }
            return entries;
        }

        /// <summary>
        /// Replaces the sizes and the offset that did not fit into 32 bits with the values of the ZIP64 extra field.
        /// </summary>
        private static void ReadZip64Extra(ZipArchiveEntry entry, byte[] data, int start, int length)
        {
            int pos = start;
            int end = start + length;
            while (pos + 4 <= end)
            {
                int id = ReadUInt16(data, pos);
                int size = ReadUInt16(data, pos + 2);
                if (id == Zip64ExtraId)
                {
                    int p = pos + 4;
                    if ((entry.UncompressedSize == 0xFFFFFFFFL) && (p + 8 <= end)) { entry.UncompressedSize = ReadInt64(data, p); p += 8; }
                    if ((entry.CompressedSize == 0xFFFFFFFFL) && (p + 8 <= end)) { entry.CompressedSize = ReadInt64(data, p); p += 8; }
                    if ((entry.LocalHeaderOffset == 0xFFFFFFFFL) && (p + 8 <= end)) { entry.LocalHeaderOffset = ReadInt64(data, p); }
                    return;
                }
                pos += 4 + size;
            }
        }

        /// <summary>
        /// Scans backwards for the end of central directory record, which may be followed by an archive comment.
        /// </summary>
        private long FindEndOfCentralDirectory(long length)
        {
            if (length < EocdSize)
                throw new ZipException("The stream is too short to be a ZIP archive.");

            long tailLength = Math.Min(length, EocdSize + MaxCommentLength);
            byte[] tail = ReadExactly(length - tailLength, tailLength);
            for (int i = tail.Length - EocdSize; i >= 0; i--)
            {
                if (ReadUInt32(tail, i) == EocdSignature)
                {
                    int commentLength = ReadUInt16(tail, i + 20);
                    if (i + EocdSize + commentLength == tail.Length)
                        return length - tailLength + i;
                }
            }
            throw new ZipException("End of central directory record not found: not a ZIP archive.");
        }

        internal static int ReadUInt16(byte[] data, int pos)
        {
            return data[pos] | (data[pos + 1] << 8);
        }

        internal static uint ReadUInt32(byte[] data, int pos)
        {
            return (uint)(data[pos] | (data[pos + 1] << 8) | (data[pos + 2] << 16) | (data[pos + 3] << 24));
        }

        private static long ReadInt64(byte[] data, int pos)
        {
            return (long)ReadUInt32(data, pos) | ((long)ReadUInt32(data, pos + 4) << 32);
        }

        internal const int MethodStored = 0;
        internal const int MethodDeflated = 8;
        private const int MethodAes = 99;

        internal const int FlagEncrypted = 0x0001;
        internal const int FlagDataDescriptor = 0x0008;
        private const int FlagStrongEncryption = 0x0040;
        internal const int FlagUtf8 = 0x0800;

        internal const uint LocalHeaderSignature = 0x04034b50;
        internal const uint CentralHeaderSignature = 0x02014b50;
        internal const uint EocdSignature = 0x06054b50;
        private const uint Zip64EocdSignature = 0x06064b50;
        private const uint Zip64LocatorSignature = 0x07064b50;
        private const int Zip64ExtraId = 0x0001;

        internal const int LocalHeaderSize = 30;
        internal const int CentralHeaderSize = 46;
        internal const int EocdSize = 22;
        private const int Zip64EocdSize = 56;
        private const int Zip64LocatorSize = 20;
        private const int MaxCommentLength = 0xFFFF;

        /// <summary>
        /// Names without the UTF-8 flag are in the original IBM PC character set (code page 437); Latin-1 stands in for it
        /// where that code page is not available.
        /// </summary>
        private static readonly Encoding gDosEncoding = GetDosEncoding();

        private static Encoding GetDosEncoding()
        {
            try
            {
                return Encoding.GetEncoding(437);
            }
            catch (Exception)
            {
                return Encoding.GetEncoding("ISO-8859-1");
            }
        }

        private readonly Stream mStream;
        private readonly long mOrigin;
        private readonly string mPassword;
        private readonly List<ZipArchiveEntry> mEntries;
    }

    /// <summary>
    /// An entry of a ZIP archive as described by its central directory.
    /// </summary>
    [JavaDelete("java.util.zip is used instead.")]
    internal sealed class ZipArchiveEntry
    {
        internal string Name;
        internal int Flags;
        internal int CompressionMethod;
        internal int DosTime;
        internal int DosDate;
        internal uint Crc32;
        internal long CompressedSize;
        internal long UncompressedSize;
        internal long LocalHeaderOffset;

        internal bool IsEncrypted
        {
            get { return (Flags & ZipArchiveReader.FlagEncrypted) != 0; }
        }

        /// <summary>
        /// The byte the traditional encryption uses to verify the password: the high byte of the modification time when
        /// the sizes and CRC are in a data descriptor, the high byte of the CRC otherwise.
        /// </summary>
        internal byte CrcCheckByte
        {
            get
            {
                return ((Flags & ZipArchiveReader.FlagDataDescriptor) != 0)
                    ? (byte)(DosTime >> 8)
                    : (byte)(Crc32 >> 24);
            }
        }

        /// <summary>
        /// The modification time of the entry as a local time.
        /// </summary>
        internal DateTime LastModified
        {
            get { return ZipDosTime.ToDateTime(DosDate, DosTime); }
        }
    }
}
