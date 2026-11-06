// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

using Aspose.JavaAttributes;

namespace Aspose.Common
{
    /// <summary>
    /// The traditional PKWARE encryption of ZIP entries, as specified in section 6.1 of the .ZIP File Format
    /// Specification (APPNOTE.TXT). Decryption only.
    /// </summary>
    [JavaDelete("java.util.zip is used instead.")]
    internal static class ZipCrypto
    {
        /// <summary>
        /// Decrypts the data of an entry: the 12-byte encryption header is checked against the password and removed,
        /// the rest is returned decrypted.
        /// </summary>
        /// <param name="checkByte">The byte the last byte of the encryption header must match after decryption.</param>
        internal static byte[] Decrypt(byte[] data, string password, byte checkByte)
        {
            if (data.Length < HeaderSize)
                throw new ZipException("The encrypted ZIP entry is too short.");

            uint[] keys = InitKeys(password);
            byte[] header = new byte[HeaderSize];
            for (int i = 0; i < HeaderSize; i++)
            {
                header[i] = (byte)(data[i] ^ DecryptByte(keys));
                UpdateKeys(keys, header[i]);
            }
            if (header[HeaderSize - 1] != checkByte)
                throw new ZipException("The password of the ZIP entry is wrong.");

            byte[] result = new byte[data.Length - HeaderSize];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = (byte)(data[HeaderSize + i] ^ DecryptByte(keys));
                UpdateKeys(keys, result[i]);
            }
            return result;
        }

        private static uint[] InitKeys(string password)
        {
            uint[] keys = { 0x12345678, 0x23456789, 0x34567890 };
            foreach (char c in password)
                UpdateKeys(keys, (byte)c);
            return keys;
        }

        private static void UpdateKeys(uint[] keys, byte b)
        {
            keys[0] = Crc32(keys[0], b);
            keys[1] = keys[1] + (keys[0] & 0xFF);
            keys[1] = keys[1] * 134775813 + 1;
            keys[2] = Crc32(keys[2], (byte)(keys[1] >> 24));
        }

        private static byte DecryptByte(uint[] keys)
        {
            uint temp = (keys[2] & 0xFFFF) | 2;
            return (byte)((temp * (temp ^ 1)) >> 8);
        }

        private static uint Crc32(uint crc, byte b)
        {
            uint c = (crc ^ b) & 0xFF;
            for (int k = 0; k < 8; k++)
                c = ((c & 1) != 0) ? (0xEDB88320 ^ (c >> 1)) : (c >> 1);
            return c ^ (crc >> 8);
        }

        private const int HeaderSize = 12;
    }
}
