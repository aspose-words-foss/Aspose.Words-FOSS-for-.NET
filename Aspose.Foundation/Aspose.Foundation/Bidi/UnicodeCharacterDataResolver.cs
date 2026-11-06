// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

namespace Aspose.Bidi
{
    /// <summary>
    /// Provides the Unicode bidi classes of characters.
    /// </summary>
    /// <remarks>
    /// The properties come from the Unicode Character Database through the generated <see cref="UnicodeCharacterTables"/>.
    /// </remarks>
    [CodePorting.Translator.Cs2Cpp.CppConstexpr]
    public static class UnicodeCharacterDataResolver
    {
        /// <summary>
        /// Returns the bidi class of the specified character.
        /// </summary>
        public static BidiCharacterType GetBidiCharacterType(char c)
        {
            return (BidiCharacterType)gBidiClasses[c];
        }

        /// <summary>
        /// Returns <c>true</c>, if the specified character has a strong bidi class: L, R or AL.
        /// </summary>
        public static bool IsStrongBidiCharacterType(char c)
        {
            BidiCharacterType bidiClass = GetBidiCharacterType(c);
            return (bidiClass == BidiCharacterType.L) ||
                (bidiClass == BidiCharacterType.R) ||
                (bidiClass == BidiCharacterType.AL);
        }

        /// <summary>
        /// Parses 4 hex digits of the specified string that start at the specified index.
        /// </summary>
        internal static int ParseHex4(string s, int start)
        {
            int result = 0;
            for (int i = start; i < start + 4; i++)
            {
                char digit = s[i];
                int digitValue = (digit <= '9')
                    ? digit - '0'
                    : digit - 'A' + 10;
                result = (result << 4) | digitValue;
            }
            return result;
        }

        /// <summary>
        /// Expands a table of ranges (see <see cref="UnicodeCharacterTables"/>) into an array with a value for every character.
        /// </summary>
        private static byte[] ExpandRanges(string ranges)
        {
            byte[] values = new byte[CharCount];
            for (int i = 0; i < ranges.Length; i += RangeLength)
            {
                int first = ParseHex4(ranges, i);
                int next = (i + RangeLength < ranges.Length)
                    ? ParseHex4(ranges, i + RangeLength)
                    : CharCount;
                char code = ranges[i + 4];
                byte value = (byte)((code <= 'Z')
                    ? code - 'A'
                    : code - 'a' + 26);
                for (int c = first; c < next; c++)
                {
                    values[c] = value;
                }
            }
            return values;
        }

        private const int CharCount = 0x10000;
        private const int RangeLength = 5;

        private static readonly byte[] gBidiClasses = ExpandRanges(UnicodeCharacterTables.BidiClassRanges);
    }
}
