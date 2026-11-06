// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.

namespace Aspose.Bidi
{
    /// <summary>
    /// Bidi classes of characters, the Bidi_Class property of the Unicode Character Database.
    /// </summary>
    /// <remarks>
    /// The names are the short property value names used by UnicodeData.txt and by the Unicode bidirectional algorithm
    /// (https://www.unicode.org/reports/tr9/, Table 4). Only the classes of Unicode 5.1 are listed.
    /// </remarks>
    public enum BidiCharacterType
    {
        /// <summary>
        /// Strong left-to-right: most letters of left-to-right scripts, LEFT-TO-RIGHT MARK.
        /// </summary>
        L,

        /// <summary>
        /// Strong right-to-left: Hebrew and other right-to-left scripts, RIGHT-TO-LEFT MARK.
        /// </summary>
        R,

        /// <summary>
        /// Strong right-to-left Arabic letter: Arabic, Syriac, Thaana.
        /// </summary>
        AL,

        /// <summary>
        /// European number: European digits, Eastern Arabic-Indic digits.
        /// </summary>
        EN,

        /// <summary>
        /// European number separator: plus and minus signs.
        /// </summary>
        ES,

        /// <summary>
        /// European number terminator: currency symbols, percent and degree signs.
        /// </summary>
        ET,

        /// <summary>
        /// Arabic number: Arabic-Indic digits, Arabic decimal and thousands separators.
        /// </summary>
        AN,

        /// <summary>
        /// Common number separator: colon, comma, full stop, no-break space.
        /// </summary>
        CS,

        /// <summary>
        /// Nonspacing mark: characters of general category Mn and Me.
        /// </summary>
        NSM,

        /// <summary>
        /// Boundary neutral: default ignorable characters such as SOFT HYPHEN and ZERO WIDTH SPACE, control characters.
        /// </summary>
        BN,

        /// <summary>
        /// Paragraph separator: line feed, carriage return, PARAGRAPH SEPARATOR.
        /// </summary>
        B,

        /// <summary>
        /// Segment separator: tab.
        /// </summary>
        S,

        /// <summary>
        /// Whitespace: space, form feed, LINE SEPARATOR.
        /// </summary>
        WS,

        /// <summary>
        /// Other neutral: most punctuation and symbols.
        /// </summary>
        ON,

        /// <summary>
        /// LEFT-TO-RIGHT EMBEDDING.
        /// </summary>
        LRE,

        /// <summary>
        /// LEFT-TO-RIGHT OVERRIDE.
        /// </summary>
        LRO,

        /// <summary>
        /// RIGHT-TO-LEFT EMBEDDING.
        /// </summary>
        RLE,

        /// <summary>
        /// RIGHT-TO-LEFT OVERRIDE.
        /// </summary>
        RLO,

        /// <summary>
        /// POP DIRECTIONAL FORMATTING.
        /// </summary>
        PDF
    }
}
