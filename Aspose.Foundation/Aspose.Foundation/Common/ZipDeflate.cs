// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.JavaAttributes;

namespace Aspose.Common
{
    /// <summary>
    /// Deflate and zlib streams over <see cref="System.IO.Compression.DeflateStream"/>, CRC-32 and the MS-DOS date
    /// and time of ZIP entries.
    /// </summary>
    [JavaDelete("java.util.zip is used instead.")]
    internal static class ZipDeflate
    {
        /// <summary>
        /// Opens a stream that decompresses the entry data of the given ZIP compression method.
        /// </summary>
        internal static Stream OpenDecompressed(Stream compressed, int compressionMethod)
        {
            switch (compressionMethod)
            {
                case ZipArchiveReader.MethodStored:
                    return compressed;
                case ZipArchiveReader.MethodDeflated:
                    return new DeflateStream(compressed, CompressionMode.Decompress, false);
                default:
                    throw new ZipException(string.Format("The ZIP entry uses compression method {0}, which is not supported.",
                        compressionMethod));
            }
        }

        /// <summary>
        /// Copies the input to the output until the end of the input and returns the CRC-32 of the copied bytes.
        /// </summary>
        internal static uint CopyWithCrc(Stream input, Stream output)
        {
            long count;
            return CopyWithCrc(input, output, out count);
        }

        internal static uint CopyWithCrc(Stream input, Stream output, out long count)
        {
            byte[] buffer = new byte[BufferSize];
            uint crc = 0xFFFFFFFF;
            count = 0;
            int read;
            while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                for (int i = 0; i < read; i++)
                    crc = gCrcTable[(crc ^ buffer[i]) & 0xFF] ^ (crc >> 8);
                output.Write(buffer, 0, read);
                count += read;
            }
            return crc ^ 0xFFFFFFFF;
        }

        private static readonly uint[] gCrcTable = MakeCrcTable();

        /// <summary>
        /// The reflected CRC-32 table with the polynomial 0xEDB88320, as used by ZIP and zlib.
        /// </summary>
        private static uint[] MakeCrcTable()
        {
            uint[] table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                    c = ((c & 1) != 0) ? (0xEDB88320 ^ (c >> 1)) : (c >> 1);
                table[n] = c;
            }
            return table;
        }

        private const int BufferSize = 64 * 1024;
    }

    /// <summary>
    /// A zlib stream (RFC 1950): a two-byte header, deflate data and the Adler-32 checksum of the uncompressed data.
    /// </summary>
    /// <remarks>
    /// <see cref="System.IO.Compression.DeflateStream"/> handles raw deflate only, and the zlib wrapper class of newer
    /// frameworks is not available on all targets of this library.
    /// </remarks>
    [JavaDelete("java.util.zip is used instead.")]
    internal sealed class ZlibStream : Stream
    {
        /// <summary>
        /// Creates a stream that compresses what is written to it, or decompresses what is read from it.
        /// </summary>
        /// <param name="stream">The zlib data: read from it when decompressing, written to it when compressing.</param>
        /// <param name="mode">Compress or decompress.</param>
        /// <param name="leaveOpen">Whether the underlying stream stays open when this one is disposed.</param>
        internal ZlibStream(Stream stream, CompressionMode mode, bool leaveOpen)
        {
            mStream = stream;
            mMode = mode;
            mLeaveOpen = leaveOpen;

            if (mode == CompressionMode.Decompress)
            {
                int cmf = stream.ReadByte();
                int flg = stream.ReadByte();
                if ((cmf < 0) || (flg < 0) || ((cmf & 0x0F) != 8) || (((cmf << 8) | flg) % 31 != 0))
                    throw new ZipException("Bad zlib header.");
                if ((flg & 0x20) != 0)
                    throw new ZipException("A zlib preset dictionary is not supported.");
                mDeflate = new DeflateStream(stream, CompressionMode.Decompress, true);
            }
            else
            {
                // Deflate with a 32K window and the default compression level, no preset dictionary; FCHECK makes the
                // header a multiple of 31.
                stream.WriteByte(0x78);
                stream.WriteByte(0x9C);
                mDeflate = new DeflateStream(stream, CompressionLevel.Optimal, true);
            }
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int read = mDeflate.Read(buffer, offset, count);
            UpdateAdler(buffer, offset, read);
            return read;
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            UpdateAdler(buffer, offset, count);
            mDeflate.Write(buffer, offset, count);
        }

        public override void Flush()
        {
            mDeflate.Flush();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !mDisposed)
            {
                mDisposed = true;
                mDeflate.Dispose();
                if (mMode == CompressionMode.Compress)
                {
                    uint adler = (mAdlerB << 16) | mAdlerA;
                    mStream.WriteByte((byte)(adler >> 24));
                    mStream.WriteByte((byte)(adler >> 16));
                    mStream.WriteByte((byte)(adler >> 8));
                    mStream.WriteByte((byte)adler);
                }
                if (!mLeaveOpen)
                    mStream.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Adler-32 over the uncompressed bytes. The checksum in the stream is not verified on reading, as the deflate
        /// data has its own integrity checks and the callers know the expected length.
        /// </summary>
        private void UpdateAdler(byte[] buffer, int offset, int count)
        {
            for (int i = 0; i < count; i++)
            {
                mAdlerA = (mAdlerA + buffer[offset + i]) % AdlerModulus;
                mAdlerB = (mAdlerB + mAdlerA) % AdlerModulus;
            }
        }

        public override bool CanRead { get { return mMode == CompressionMode.Decompress; } }
        public override bool CanSeek { get { return false; } }
        public override bool CanWrite { get { return mMode == CompressionMode.Compress; } }
        public override long Length { get { throw new NotSupportedException(); } }
        public override long Position { get { throw new NotSupportedException(); } set { throw new NotSupportedException(); } }
        public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
        public override void SetLength(long value) { throw new NotSupportedException(); }

        private const uint AdlerModulus = 65521;

        private readonly Stream mStream;
        private readonly CompressionMode mMode;
        private readonly bool mLeaveOpen;
        private readonly DeflateStream mDeflate;
        private uint mAdlerA = 1;
        private uint mAdlerB;
        private bool mDisposed;
    }

    /// <summary>
    /// Conversion between <see cref="DateTime"/> and the MS-DOS date and time of ZIP entries (local time,
    /// two-second resolution, years 1980 to 2107).
    /// </summary>
    [JavaDelete("java.util.zip is used instead.")]
    internal static class ZipDosTime
    {
        internal static DateTime ToDateTime(int dosDate, int dosTime)
        {
            int year = 1980 + (dosDate >> 9);
            int month = (dosDate >> 5) & 0x0F;
            int day = dosDate & 0x1F;
            int hour = dosTime >> 11;
            int minute = (dosTime >> 5) & 0x3F;
            int second = (dosTime & 0x1F) * 2;
            try
            {
                return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Local);
            }
            catch (ArgumentOutOfRangeException)
            {
                // An invalid timestamp, for example all zeros. MS-DOS itself could not have made it.
                return new DateTime(1980, 1, 1, 0, 0, 0, DateTimeKind.Local);
            }
        }

        internal static void FromDateTime(DateTime time, out int dosDate, out int dosTime)
        {
            if (time.Year < 1980)
                time = new DateTime(1980, 1, 1, 0, 0, 0, time.Kind);
            else if (time.Year > 2107)
                time = new DateTime(2107, 12, 31, 23, 59, 58, time.Kind);

            dosDate = ((time.Year - 1980) << 9) | (time.Month << 5) | time.Day;
            dosTime = (time.Hour << 11) | (time.Minute << 5) | (time.Second / 2);
        }
    }
}
