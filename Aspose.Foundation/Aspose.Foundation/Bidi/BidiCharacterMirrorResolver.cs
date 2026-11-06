// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

namespace Aspose.Bidi
{
    /// <summary>
    /// Provides mirrored counterparts of characters, such as ')' for '('.
    /// </summary>
    /// <remarks>
    /// The pairs come from the Bidi_Mirroring_Glyph property of the Unicode Character Database through the generated
    /// <see cref="UnicodeCharacterTables"/>.
    /// </remarks>
    public static class BidiCharacterMirrorResolver
    {
        /// <summary>
        /// Returns the mirrored counterpart of the specified character, or the character itself if it has none.
        /// </summary>
        public static char GetBidiCharacterMirror(char c)
        {
            int low = 0;
            int high = gCharacters.Length - 1;
            while (low <= high)
            {
                int middle = (low + high) / 2;
                char middleChar = gCharacters[middle];
                if (middleChar == c)
                {
                    return gMirrors[middle];
                }

                if (middleChar < c)
                {
                    low = middle + 1;
                }
                else
                {
                    high = middle - 1;
                }
            }
            return c;
        }

        /// <summary>
        /// Takes either the characters or their mirrors from the pairs of <see cref="UnicodeCharacterTables.Mirrors"/>.
        /// </summary>
        private static char[] ReadPairs(bool takeMirrors)
        {
            string pairs = UnicodeCharacterTables.Mirrors;
            char[] result = new char[pairs.Length / PairLength];
            int offset = takeMirrors ? 4 : 0;
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = (char)UnicodeCharacterDataResolver.ParseHex4(pairs, i * PairLength + offset);
            }
            return result;
        }

        private const int PairLength = 8;

        /// <summary>
        /// Characters that have mirrored counterparts, sorted.
        /// </summary>
        private static readonly char[] gCharacters = ReadPairs(false);

        /// <summary>
        /// The mirrored counterparts of <see cref="gCharacters"/>.
        /// </summary>
        private static readonly char[] gMirrors = ReadPairs(true);
    }
}
