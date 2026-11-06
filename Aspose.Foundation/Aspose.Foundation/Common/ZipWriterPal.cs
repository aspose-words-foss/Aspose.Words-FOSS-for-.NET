// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 28/07/2010 by Roman Korchagin

using System;
using System.IO;
using System.IO.Compression;
using Aspose.JavaAttributes;

namespace Aspose.Common
{
    /// <summary>
    /// Implement this class in Java manually.
    ///
    /// This class abstracts the ZIP library.
    /// </summary>
    [JavaManual("Platform abstraction for the ZIP library. Manual porting by design.")]
    public sealed class ZipWriterPal : IDisposable
    {
        public ZipWriterPal(Stream dstStream)
            : this(dstStream, DefaultCompressionLevel, DefaultZip64Mode)
        {
        }

        /// <summary>
        /// Creates a new ZipWriterPal object with a specific destination stream and compression level.
        /// </summary>
        public ZipWriterPal(Stream dstStream, ZipCompressionLevel compressionLevel, Zip64Option zip64)
        {
            mWriter = new ZipArchiveWriter(dstStream, ToCompressionLevel(compressionLevel), zip64);
            mWriter.SetDeflateLevelFlags(ToDeflateLevelFlags(compressionLevel));
        }

        public void Dispose()
        {
            // The writer holds no resources of its own; see the remarks of ZipReaderPal.
        }

        /// <summary>
        /// Adds a new entry to the zip archive.
        /// The caller needs to keep the entry stream open until your call <see cref="Finish"/>.
        /// The caller is responsible for disposing the entry stream after that.
        /// </summary>
        public void AddEntry(string fileName, Stream srcStream)
        {
            AddEntry(fileName, srcStream, DateTime.MinValue);
        }

        /// <summary>
        /// Adds a new entry to the zip archive.
        /// If useEntryDateTime is true, then entryDateTime will be used for the LastModified property of the entry.
        /// </summary>
        internal void AddEntry(string fileName, Stream srcStream, DateTime entryDateTime)
        {
            // DateTime.MinValue means that entryDateTime wasn't set; the entry then gets the current time, which is
            // the fixed time of the test mode when tests run.
            DateTime lastModified = DateTime.MinValue.Equals(entryDateTime)
                ? DateTimeUtil.GetNow()
                : entryDateTime.ToLocalTime();

            mWriter.AddEntry(fileName, srcStream, lastModified, mCompress);
        }

        /// <summary>
        /// Adds a stored (uncompressed) entry to the zip archive.
        /// </summary>
        public void AddStoredEntry(string fileName, byte[] data)
        {
            mWriter.AddEntry(fileName, new MemoryStream(data, false), DateTimeUtil.GetNow(), false);
        }

        /// <summary>
        /// Finalizes writing of the zip archive.
        /// </summary>
        public void Finish()
        {
            mWriter.Finish();
        }

        /// <summary>
        /// Maps the nine zlib levels onto the levels of <see cref="System.IO.Compression.DeflateStream"/>.
        /// </summary>
        private CompressionLevel ToCompressionLevel(ZipCompressionLevel level)
        {
            mCompress = level != ZipCompressionLevel.None;
            if (level == ZipCompressionLevel.None)
                return CompressionLevel.NoCompression;
            return (level <= ZipCompressionLevel.Level3)
                ? CompressionLevel.Fastest
                : CompressionLevel.Optimal;
        }

        /// <summary>
        /// The general purpose flag bits with which PKZIP records the deflate level: super fast (1) 0x6, fast (2-3) 0x4,
        /// normal (4-8) 0x0, maximum (9) 0x2. Kept as the previous ZIP library wrote them (WORDSNET-20169).
        /// </summary>
        private static int ToDeflateLevelFlags(ZipCompressionLevel level)
        {
            if (level == ZipCompressionLevel.Level1)
                return 0x0006;
            if ((level == ZipCompressionLevel.Level2) || (level == ZipCompressionLevel.Level3))
                return 0x0004;
            if (level == ZipCompressionLevel.Level9)
                return 0x0002;
            return 0;
        }

        internal const ZipCompressionLevel DefaultCompressionLevel = ZipCompressionLevel.Level5;
        internal const Zip64Option DefaultZip64Mode = Zip64Option.Never;

        private readonly ZipArchiveWriter mWriter;
        private bool mCompress;
    }
}
