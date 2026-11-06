// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

namespace Aspose.Bidi
{
    /// <summary>
    /// Characters with a special meaning for the Unicode bidirectional algorithm.
    /// </summary>
    public static class BidiChars
    {
        /// <summary>
        /// LEFT-TO-RIGHT EMBEDDING.
        /// </summary>
        public const char LRE = '‪';

        /// <summary>
        /// RIGHT-TO-LEFT EMBEDDING.
        /// </summary>
        public const char RLE = '‫';

        /// <summary>
        /// POP DIRECTIONAL FORMATTING, ends the last embedding or override.
        /// </summary>
        public const char PDF = '‬';

        /// <summary>
        /// LEFT-TO-RIGHT OVERRIDE.
        /// </summary>
        public const char LRO = '‭';

        /// <summary>
        /// RIGHT-TO-LEFT OVERRIDE.
        /// </summary>
        public const char RLO = '‮';

        /// <summary>
        /// A noncharacter used where "no character" is needed, for example past the end of text.
        /// </summary>
        public const char NotAChar = '￿';
    }
}
