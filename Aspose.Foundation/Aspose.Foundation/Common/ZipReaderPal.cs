// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 25/06/2010 by Roman Korchagin

using System;
using System.Collections.Generic;
using System.IO;

using Aspose.IO;
using Aspose.JavaAttributes;

namespace Aspose.Common
{
    /// <summary>
    /// This class abstracts the ZIP library.
    ///
    /// Note this class is disposable only for autoporting to Java. This class does not close the stream!
    /// </summary>
    [JavaManual("Platform abstraction for the ZIP library. Manual porting by design.")]
    public sealed class ZipReaderPal : IDisposable
    {
        public ZipReaderPal(Stream stream) : this(stream, null)
        {
        }

        public ZipReaderPal(Stream stream, string password)
        {
            mArchive = new ZipArchiveReader(stream, password);
            mEntries = mArchive.Entries.GetEnumerator();
        }

        public ZipReaderPal(string fileName)
        {
            mFileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
            mArchive = new ZipArchiveReader(mFileStream, null);
            mEntries = mArchive.Entries.GetEnumerator();
        }

        public bool MoveToNextEntry()
        {
            return mEntries.MoveNext();
        }

        public string EntryFileName
        {
            get { return CurrentEntry.Name; }
        }

        public short EntryCompressionMethod
        {
            get { return (short)CurrentEntry.CompressionMethod; }
        }

        public static byte[] FileHeaderSignature
        {
            get { return gFileHeaderSignature; }
        }

        /// <summary>
        /// Extract content of the current zip entry into a new memory stream.
        /// The returned stream's position is set to 0.
        /// </summary>
        public MemoryStream LoadEntryToMemory()
        {
            MemoryStream result = new MemoryStream();
            ExtractEntryToStream(result);
            result.Position = 0;
            return result;
        }

        /// <summary>
        /// Extract content of the current zip entry into a new byte array.
        /// </summary>
        public byte[] LoadEntryToByteArray()
        {
            return StreamUtil.CopyStreamToByteArray(LoadEntryToMemory());
        }

        /// <summary>
        /// Extract content of the current zip entry into the specified stream.
        /// </summary>
        public void ExtractEntryToStream(Stream stream)
        {
            mArchive.Extract(CurrentEntry, stream);
        }

        internal long EntryLength
        {
            get { return CurrentEntry.UncompressedSize; }
        }

        /// <summary>
        /// Loads compressed content of the current zip entry into a new memory stream.
        /// The returned stream should decompress entry while reading the stream.
        /// </summary>
        public MemoryStream LoadCompressedEntryToMemory()
        {
            return new ZipStream(new MemoryStream(GetEntryCompressedBytes()), EntryLength, IsCompressedEntry);
        }

        /// <summary>
        /// Loads compressed content of the current zip entry into a new byte array.
        /// Stores it as a special compressed data chunk which is marked by a header.
        /// </summary>
        public byte[] LoadCompressedEntryToByteArray()
        {
            return CompressedData.Create(GetEntryCompressedBytes(), EntryLength, IsCompressedEntry);
        }

        /// <summary>
        /// Creates a new memory stream which is based on the compressed stream.
        /// The returned stream should decompress data while reading the stream.
        /// </summary>
        /// <remarks>
        /// Returns ZipStream on .Net.
        /// Since Java hasn't ZipStream, returns already decompressed MemoryStream on Java.
        /// </remarks>
        internal static MemoryStream LoadCompressedEntryToMemory(Stream inputStream)
        {
            try
            {
                BinaryReader reader = new BinaryReader(inputStream);
                long length = reader.ReadInt64();
                bool isCompressed = reader.ReadBoolean();
                int compressedSize = reader.ReadInt32();
                MemoryStream compressedData = new MemoryStream(reader.ReadBytes(compressedSize));
                return new ZipStream(compressedData, length, isCompressed);
            }
            catch (Exception ex)
            {
                if (ex is ZipException)
                    throw;
                else
                    throw new ZipException("Cannot create ZipStream from byte array", ex);
            }
        }

        /// <summary>
        /// Returns LastModified property of the current entry.
        /// </summary>
        internal DateTime EntryLastModified
        {
            get { return CurrentEntry.LastModified; }
        }

        /// <summary>
        /// Returns compressed bytes of the current entry.
        /// </summary>
        private byte[] GetEntryCompressedBytes()
        {
            try
            {
                return mArchive.ReadCompressedBytes(CurrentEntry);
            }
            catch (Exception ex)
            {
                if (ex is ZipException)
                    throw;
                else
                    throw new ZipException("Cannot extract compressed bytes", ex);
            }
        }

        /// <summary>
        /// Returns true if current entry stream is compressed.
        /// </summary>
        private bool IsCompressedEntry
        {
            get { return CurrentEntry.CompressionMethod == ZipArchiveReader.MethodDeflated; }
        }

        private ZipArchiveEntry CurrentEntry
        {
            get { return mEntries.Current; }
        }

        /// <summary>
        /// Closes the file when the reader was created over a file name; a stream given by the caller stays open.
        /// </summary>
        public void Dispose()
        {
            if (mFileStream != null)
                mFileStream.Dispose();
        }

        private readonly ZipArchiveReader mArchive;
        private readonly IEnumerator<ZipArchiveEntry> mEntries;
        private readonly FileStream mFileStream;
        private static readonly byte[] gFileHeaderSignature = new byte[] { 80, 75, 3, 4 };
    }
}
