// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

using System.IO;
using Aspose.JavaAttributes;
using NUnit.Framework;

namespace Aspose.Words.Tests.Generators.OleControls
{
    /// <summary>
    /// Generates Aspose.Words\Resources\OleIcons\RadioChecked.wmf and RadioUnchecked.wmf, the images that
    /// <c>ShapeValidator.UpdateOleControlImage</c> gives to HTML option (radio button) OLE controls.
    /// </summary>
    /// <remarks>
    /// Each image is a small Windows Metafile drawn from scratch: a white 27 x 24 pixel box (the size of the
    /// shape, 20.25 x 18 points at 96 dpi) with a radio button circle of 13 pixels at (1, 5), and a dot inside
    /// when the button is checked.
    /// </remarks>
    [JavaDelete("Not porting to Java.")]
    [TestFixture]
    public class RadioButtonImagesGenerator
    {
        [Test, Explicit("Regenerates resources.")]
        public void TestGenerate()
        {
            Generate(TestUtil.GetInRootPath(@"Aspose.Words\Resources\OleIcons\"));
        }

        /// <summary>
        /// Writes both images into the given folder.
        /// </summary>
        internal static void Generate(string outputFolder)
        {
            File.WriteAllBytes(Path.Combine(outputFolder, "RadioChecked.wmf"), CreateImage(true));
            File.WriteAllBytes(Path.Combine(outputFolder, "RadioUnchecked.wmf"), CreateImage(false));
        }

        internal static byte[] CreateImage(bool isChecked)
        {
            MemoryStream records = new MemoryStream();
            BinaryWriter writer = new BinaryWriter(records);

            WriteRecord(writer, MetaSetWindowOrg, 0, 0);
            WriteRecord(writer, MetaSetWindowExt, Height, Width);

            // Objects 0 and 1: the pen and the brush of the circle.
            WriteRecord(writer, MetaCreatePenIndirect, PsSolid, 1, 0, Lo(OutlineColor), Hi(OutlineColor));
            WriteRecord(writer, MetaCreateBrushIndirect, BsSolid, Lo(White), Hi(White), 0);

            // White background: PATBLT with the brush and PATCOPY.
            WriteRecord(writer, MetaSelectObject, 1);
            WriteRecord(writer, MetaPatBlt, Lo(PatCopy), Hi(PatCopy), Height, Width, 0, 0);

            // The circle. Rectangles are bottom, right, top, left; right and bottom are exclusive.
            WriteRecord(writer, MetaSelectObject, 0);
            WriteRecord(writer, MetaEllipse, CircleTop + CircleSize, CircleLeft + CircleSize, CircleTop, CircleLeft);

            int objectCount = 2;
            if (isChecked)
            {
                // Objects 2 and 3: the pen and the brush of the dot.
                WriteRecord(writer, MetaCreatePenIndirect, PsSolid, 1, 0, Lo(DotColor), Hi(DotColor));
                WriteRecord(writer, MetaCreateBrushIndirect, BsSolid, Lo(DotColor), Hi(DotColor), 0);
                WriteRecord(writer, MetaSelectObject, 2);
                WriteRecord(writer, MetaSelectObject, 3);
                int dotOffset = (CircleSize - DotSize) / 2;
                WriteRecord(writer, MetaEllipse, CircleTop + dotOffset + DotSize, CircleLeft + dotOffset + DotSize,
                    CircleTop + dotOffset, CircleLeft + dotOffset);
                objectCount = 4;
            }

            WriteRecord(writer, MetaEof);
            writer.Flush();
            byte[] body = records.ToArray();

            MemoryStream result = new MemoryStream();
            BinaryWriter resultWriter = new BinaryWriter(result);
            WritePlaceableHeader(resultWriter);
            WriteHeader(resultWriter, body, objectCount);
            resultWriter.Write(body);
            resultWriter.Flush();
            return result.ToArray();
        }

        /// <summary>
        /// Writes the 22-byte placeable header: bounding box in pixels at 96 pixels per inch.
        /// </summary>
        private static void WritePlaceableHeader(BinaryWriter writer)
        {
            short[] words = { unchecked((short)0xCDD7), unchecked((short)0x9AC6), 0, 0, 0, Width, Height, 96, 0, 0, 0 };
            ushort checksum = 0;
            for (int i = 0; i < 10; i++)
                checksum ^= (ushort)words[i];
            words[10] = (short)checksum;
            foreach (short word in words)
                writer.Write(word);
        }

        /// <summary>
        /// Writes the 18-byte metafile header.
        /// </summary>
        private static void WriteHeader(BinaryWriter writer, byte[] body, int objectCount)
        {
            int maxRecordWords = 0;
            for (int offset = 0; offset < body.Length; )
            {
                int recordWords = (int)(body[offset] | (body[offset + 1] << 8) | (body[offset + 2] << 16) | (body[offset + 3] << 24));
                if (recordWords > maxRecordWords)
                    maxRecordWords = recordWords;
                offset += recordWords * 2;
            }

            writer.Write((short)1);                    // Memory metafile.
            writer.Write((short)9);                    // Header size in words.
            writer.Write((short)0x0300);               // Version.
            writer.Write(9 + body.Length / 2);         // File size in words.
            writer.Write((short)objectCount);
            writer.Write(maxRecordWords);
            writer.Write((short)0);                    // Unused.
        }

        private static void WriteRecord(BinaryWriter writer, short function, params int[] parameters)
        {
            writer.Write(3 + parameters.Length);
            writer.Write(function);
            foreach (int parameter in parameters)
                writer.Write((short)parameter);
        }

        private static int Lo(int value)
        {
            return value & 0xFFFF;
        }

        private static int Hi(int value)
        {
            return (value >> 16) & 0xFFFF;
        }

        private const short MetaEof = 0x0000;
        private const short MetaSetWindowOrg = 0x020B;
        private const short MetaSetWindowExt = 0x020C;
        private const short MetaSelectObject = 0x012D;
        private const short MetaPatBlt = 0x061D;
        private const short MetaEllipse = 0x0418;
        private const short MetaCreatePenIndirect = 0x02FA;
        private const short MetaCreateBrushIndirect = 0x02FC;

        private const int PsSolid = 0;
        private const int BsSolid = 0;
        private const int PatCopy = 0x00F00021;

        // COLORREF values are 0x00BBGGRR.
        private const int White = 0x00FFFFFF;
        private const int OutlineColor = 0x00808080;
        private const int DotColor = 0x00000000;

        private const short Width = 27;
        private const short Height = 24;
        private const int CircleLeft = 1;
        private const int CircleTop = 5;
        private const int CircleSize = 13;
        private const int DotSize = 5;
    }
}
