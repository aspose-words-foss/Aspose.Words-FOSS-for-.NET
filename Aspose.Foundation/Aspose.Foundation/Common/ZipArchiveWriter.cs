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
    /// Writes a ZIP archive: every entry is compressed into memory when it is added, so that its local header can carry
    /// the sizes and the CRC, and the central directory is written by <see cref="Finish"/>.
    /// </summary>
    /// <remarks>
    /// Entries are deflated or stored; names are written in UTF-8 with the corresponding flag when they need it.
    /// ZIP64 structures are written always, never, or when a size or an offset does not fit into 32 bits, as
    /// <see cref="Zip64Option"/> says. The writer does not own the stream and writes from its current position.
    /// </remarks>
    [JavaDelete("java.util.zip is used instead.")]
    internal sealed class ZipArchiveWriter
    {
        internal ZipArchiveWriter(Stream stream, CompressionLevel compressionLevel, Zip64Option zip64)
        {
            mStream = stream;
            mOrigin = stream.Position;
            mCompressionLevel = compressionLevel;
            mZip64 = zip64;
        }

        /// <summary>
        /// Sets the general purpose flag bits 1 and 2 of deflated entries, which record the compression level used:
        /// 00 normal, 01 maximum, 10 fast, 11 super fast (PKZIP).
        /// </summary>
        internal void SetDeflateLevelFlags(int flags)
        {
            mDeflateFlags = flags & FlagDeflateLevelMask;
        }

        /// <summary>
        /// Adds an entry with the content of the stream, read from its current position to its end.
        /// </summary>
        internal void AddEntry(string name, Stream content, DateTime lastModified, bool compress)
        {
            MemoryStream data = new MemoryStream();
            uint crc;
            long uncompressedSize;
            if (compress)
            {
                using (DeflateStream deflate = new DeflateStream(data, mCompressionLevel, true))
                {
                    crc = ZipDeflate.CopyWithCrc(content, deflate, out uncompressedSize);
                }
            }
            else
            {
                crc = ZipDeflate.CopyWithCrc(content, data, out uncompressedSize);
            }

            byte[] nameBytes = Encoding.UTF8.GetBytes(name);
            bool needsUtf8 = !IsAscii(name);

            ZipArchiveEntry entry = new ZipArchiveEntry();
            entry.Name = name;
            entry.Flags = (needsUtf8 ? ZipArchiveReader.FlagUtf8 : 0) | (compress ? mDeflateFlags : 0);
            entry.CompressionMethod = compress ? ZipArchiveReader.MethodDeflated : ZipArchiveReader.MethodStored;
            ZipDosTime.FromDateTime(lastModified, out entry.DosDate, out entry.DosTime);
            entry.Crc32 = crc;
            entry.CompressedSize = data.Length;
            entry.UncompressedSize = uncompressedSize;
            entry.LocalHeaderOffset = mStream.Position - mOrigin;

            // The local header carries the sizes in the ZIP64 extra field when they do not fit or when ZIP64 is forced.
            bool zip64 = UsesZip64(entry);
            byte[] extra = zip64 ? MakeZip64Extra(entry, true) : new byte[0];

            byte[] header = new byte[ZipArchiveReader.LocalHeaderSize];
            WriteUInt32(header, 0, ZipArchiveReader.LocalHeaderSignature);
            WriteUInt16(header, 4, zip64 ? VersionNeededZip64 : VersionNeeded);
            WriteUInt16(header, 6, entry.Flags);
            WriteUInt16(header, 8, entry.CompressionMethod);
            WriteUInt16(header, 10, entry.DosTime);
            WriteUInt16(header, 12, entry.DosDate);
            WriteUInt32(header, 14, entry.Crc32);
            WriteUInt32(header, 18, zip64 ? uint.MaxValue : (uint)entry.CompressedSize);
            WriteUInt32(header, 22, zip64 ? uint.MaxValue : (uint)entry.UncompressedSize);
            WriteUInt16(header, 26, nameBytes.Length);
            WriteUInt16(header, 28, extra.Length);
            mStream.Write(header, 0, header.Length);
            mStream.Write(nameBytes, 0, nameBytes.Length);
            mStream.Write(extra, 0, extra.Length);
            data.WriteTo(mStream);

            mEntries.Add(entry);
            mNames.Add(nameBytes);
        }

        /// <summary>
        /// Writes the central directory. The archive is complete after this call.
        /// </summary>
        internal void Finish()
        {
            long directoryOffset = mStream.Position - mOrigin;
            for (int i = 0; i < mEntries.Count; i++)
            {
                ZipArchiveEntry entry = mEntries[i];
                byte[] nameBytes = mNames[i];
                bool zip64 = UsesZip64(entry);
                byte[] extra = zip64 ? MakeZip64Extra(entry, false) : new byte[0];

                byte[] header = new byte[ZipArchiveReader.CentralHeaderSize];
                WriteUInt32(header, 0, ZipArchiveReader.CentralHeaderSignature);
                WriteUInt16(header, 4, VersionMadeBy);
                WriteUInt16(header, 6, zip64 ? VersionNeededZip64 : VersionNeeded);
                WriteUInt16(header, 8, entry.Flags);
                WriteUInt16(header, 10, entry.CompressionMethod);
                WriteUInt16(header, 12, entry.DosTime);
                WriteUInt16(header, 14, entry.DosDate);
                WriteUInt32(header, 16, entry.Crc32);
                WriteUInt32(header, 20, zip64 ? uint.MaxValue : (uint)entry.CompressedSize);
                WriteUInt32(header, 24, zip64 ? uint.MaxValue : (uint)entry.UncompressedSize);
                WriteUInt16(header, 28, nameBytes.Length);
                WriteUInt16(header, 30, extra.Length);
                // Comment, disk number, internal attributes and external attributes stay zero.
                WriteUInt32(header, 42, zip64 ? uint.MaxValue : (uint)entry.LocalHeaderOffset);
                mStream.Write(header, 0, header.Length);
                mStream.Write(nameBytes, 0, nameBytes.Length);
                mStream.Write(extra, 0, extra.Length);
            }
            long directorySize = mStream.Position - mOrigin - directoryOffset;

            bool zip64Directory = (mZip64 == Zip64Option.Always) ||
                (mEntries.Count >= 0xFFFF) || (directorySize >= uint.MaxValue) || (directoryOffset >= uint.MaxValue);
            if (zip64Directory && (mZip64 == Zip64Option.Never))
                throw new ZipException("The ZIP archive needs ZIP64, which the ZIP64 option does not allow.");

            if (zip64Directory)
            {
                long zip64EocdOffset = mStream.Position - mOrigin;
                byte[] zip64Eocd = new byte[Zip64EocdSize];
                WriteUInt32(zip64Eocd, 0, Zip64EocdSignature);
                WriteInt64(zip64Eocd, 4, Zip64EocdSize - 12);
                WriteUInt16(zip64Eocd, 12, VersionMadeBy);
                WriteUInt16(zip64Eocd, 14, VersionNeededZip64);
                // Disk numbers stay zero.
                WriteInt64(zip64Eocd, 24, mEntries.Count);
                WriteInt64(zip64Eocd, 32, mEntries.Count);
                WriteInt64(zip64Eocd, 40, directorySize);
                WriteInt64(zip64Eocd, 48, directoryOffset);
                mStream.Write(zip64Eocd, 0, zip64Eocd.Length);

                byte[] locator = new byte[Zip64LocatorSize];
                WriteUInt32(locator, 0, Zip64LocatorSignature);
                WriteInt64(locator, 8, zip64EocdOffset);
                WriteUInt32(locator, 16, 1); // Total number of disks.
                mStream.Write(locator, 0, locator.Length);
            }

            byte[] eocd = new byte[ZipArchiveReader.EocdSize];
            WriteUInt32(eocd, 0, ZipArchiveReader.EocdSignature);
            WriteUInt16(eocd, 8, zip64Directory ? 0xFFFF : mEntries.Count);
            WriteUInt16(eocd, 10, zip64Directory ? 0xFFFF : mEntries.Count);
            WriteUInt32(eocd, 12, zip64Directory ? uint.MaxValue : (uint)directorySize);
            WriteUInt32(eocd, 16, zip64Directory ? uint.MaxValue : (uint)directoryOffset);
            mStream.Write(eocd, 0, eocd.Length);
            mStream.Flush();
        }

        private bool UsesZip64(ZipArchiveEntry entry)
        {
            bool needed = (entry.CompressedSize >= uint.MaxValue) || (entry.UncompressedSize >= uint.MaxValue) ||
                (entry.LocalHeaderOffset >= uint.MaxValue);
            switch (mZip64)
            {
                case Zip64Option.Always:
                    return true;
                case Zip64Option.AsNecessary:
                    return needed;
                default:
                    if (needed)
                        throw new ZipException("The ZIP archive needs ZIP64, which the ZIP64 option does not allow.");
                    return false;
            }
        }

        /// <summary>
        /// The ZIP64 extended information extra field: both sizes, and in the central directory also the offset.
        /// </summary>
        private static byte[] MakeZip64Extra(ZipArchiveEntry entry, bool local)
        {
            int size = local ? 16 : 24;
            byte[] extra = new byte[4 + size];
            WriteUInt16(extra, 0, Zip64ExtraId);
            WriteUInt16(extra, 2, size);
            WriteInt64(extra, 4, entry.UncompressedSize);
            WriteInt64(extra, 12, entry.CompressedSize);
            if (!local)
                WriteInt64(extra, 20, entry.LocalHeaderOffset);
            return extra;
        }

        private static bool IsAscii(string s)
        {
            foreach (char c in s)
            {
                if (c > 0x7F)
                    return false;
            }
            return true;
        }

        private static void WriteUInt16(byte[] data, int pos, int value)
        {
            data[pos] = (byte)value;
            data[pos + 1] = (byte)(value >> 8);
        }

        private static void WriteUInt32(byte[] data, int pos, uint value)
        {
            data[pos] = (byte)value;
            data[pos + 1] = (byte)(value >> 8);
            data[pos + 2] = (byte)(value >> 16);
            data[pos + 3] = (byte)(value >> 24);
        }

        private static void WriteInt64(byte[] data, int pos, long value)
        {
            WriteUInt32(data, pos, (uint)value);
            WriteUInt32(data, pos + 4, (uint)(value >> 32));
        }

        /// <summary>
        /// PKZIP 2.0: deflate and stored entries.
        /// </summary>
        private const int VersionNeeded = 20;

        /// <summary>
        /// PKZIP 4.5: ZIP64 extensions.
        /// </summary>
        private const int VersionNeededZip64 = 45;

        private const int Zip64ExtraId = 0x0001;
        private const uint Zip64EocdSignature = 0x06064b50;
        private const uint Zip64LocatorSignature = 0x07064b50;
        private const int Zip64EocdSize = 56;
        private const int Zip64LocatorSize = 20;
        private const int FlagDeflateLevelMask = 0x0006;

        /// <summary>
        /// Version 2.0, made on MS-DOS (upper byte zero): the external attributes are DOS attributes, all zero.
        /// </summary>
        private const int VersionMadeBy = 20;

        private readonly Stream mStream;
        private readonly long mOrigin;
        private readonly CompressionLevel mCompressionLevel;
        private readonly Zip64Option mZip64;
        private int mDeflateFlags;
        private readonly List<ZipArchiveEntry> mEntries = new List<ZipArchiveEntry>();
        private readonly List<byte[]> mNames = new List<byte[]>();
    }
}
