// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 31/07/2014 by Victor Chebotok

using System;
using System.Collections.Generic;
using System.Text;
using Aspose.Collections;

namespace Aspose.Bidi
{
    /// <summary>
    /// Implements the Unicode bidirectional algorithm.
    /// </summary>
    /// <remarks>
    /// The Unicode bidirectional algorithm examines implicit and explicit directionality of text characters and splits
    /// the text into left-to-right and right-to-left runs.
    /// For description of the algorithm see http://www.unicode.org/reports/tr9/
    /// Our implementation also reorders the resulting runs in some cases to convert the text from visual to logical order
    /// and to arrange runs as required by MS Word.
    /// </remarks>
    /// JAVA: mData and gFieldMasks arrays type is changed from unsigned long to (signed) long for autoportability to Java.
    [CodePorting.Translator.Cs2Cpp.CppConstexpr]
    public class BidiAlgorithm
    {
        /// <summary>
        /// Processes text with the Unicode bidirectional algorithm.
        /// </summary>
        /// <param name="text">The text to process.</param>
        /// <param name="isRtlParagraph">
        /// Indicates the direction of the paragraph that the text belongs to.
        /// <c>false</c> - left-to-right (LTR), <c>true</c> - right-to-left (RTL).
        /// </param>
        /// <returns>The text split into an array of runs by bidirectional embedding level.</returns>
        public static BidiRun[] Apply(string text, bool isRtlParagraph)
        {
            return Apply(new BidiSourceRun[] { new BidiSourceRun(text) }, isRtlParagraph, false, false);
        }

        /// <summary>
        /// Processes text with the Unicode bidirectional algorithm.
        /// </summary>
        /// <param name="sourceRuns">Runs of text to process.</param>
        /// <param name="isRtlParagraph">
        /// Indicates the direction of the paragraph that the text belongs to.
        /// <c>false</c> - left-to-right (LTR), <c>true</c> - right-to-left (RTL).
        /// </param>
        /// <param name="isVisuallyOrdered"></param>
        /// <param name="convertToMsWordOrder">
        /// Indicates whether the resulting runs must be rearranged in order required by MS Word.
        /// If this flag is <c>false</c>, the algorithm will split the text into runs as described in the specification.
        /// If this flag is <c>true</c>, the resulting runs will be additionally processed to put them into the document model
        /// (embedded RTL fragments will be reversed and level of numeric runs will be decreased).
        /// </param>
        /// <returns>The text split into an array of runs by bidirectional embedding level.</returns>
        public static BidiRun[] Apply(BidiSourceRun[] sourceRuns, bool isRtlParagraph, bool isVisuallyOrdered,
            bool convertToMsWordOrder)
        {
            BidiAlgorithm algorithm = new BidiAlgorithm(sourceRuns, isRtlParagraph, isVisuallyOrdered, convertToMsWordOrder);
            algorithm.Apply();
            return algorithm.GetResult();
        }

        /// <summary>
        /// Processes text of a single paragraph with the Unicode bidirectional algorithm the way MS Word forms a field result.
        /// </summary>
        /// <remarks>
        /// MS Word does not raise a number above the level of its context: every European or Arabic number gets the embedding
        /// level of the character before it, or the paragraph level at the start of the text, although rules I1 and I2
        /// of the algorithm say otherwise.
        /// </remarks>
        /// <param name="text">The text to process. Must not contain paragraph separators.</param>
        /// <param name="isRtlParagraph">
        /// Indicates the direction of the paragraph that the text belongs to.
        /// <c>false</c> - left-to-right (LTR), <c>true</c> - right-to-left (RTL).
        /// </param>
        /// <returns>The text split into an array of runs by embedding level, in logical order.</returns>
        public static BidiRun[] ApplyToFieldResult(string text, bool isRtlParagraph)
        {
            BidiAlgorithm algorithm = new BidiAlgorithm(new BidiSourceRun[] { new BidiSourceRun(text) }, isRtlParagraph,
                false, false, true, false);
            algorithm.Apply();
            return algorithm.GetResult();
        }

        /// <summary>
        /// Processes text of a single paragraph with the Unicode bidirectional algorithm to insert it into the document model.
        /// </summary>
        /// <remarks>
        /// Numeric runs are put into adjacent runs as described for <see cref="Apply(BidiSourceRun[],bool,bool,bool)"/>.
        /// Unlike that method, the runs keep their logical order: they are only reversed as a whole, when the direction
        /// of the text differs from the direction of the paragraph.
        /// </remarks>
        /// <param name="text">The text to process. Must not contain paragraph separators.</param>
        /// <param name="isRtlParagraph">
        /// Indicates the direction of the paragraph that the text belongs to.
        /// <c>false</c> - left-to-right (LTR), <c>true</c> - right-to-left (RTL).
        /// </param>
        /// <returns>The text split into an array of runs.</returns>
        public static BidiRun[] ApplyToInsertedText(string text, bool isRtlParagraph)
        {
            BidiAlgorithm algorithm = new BidiAlgorithm(new BidiSourceRun[] { new BidiSourceRun(text) }, isRtlParagraph,
                false, true, false, true);
            algorithm.Apply();
            return algorithm.GetResult();
        }

        /// <summary>
        /// Determines implicit paragraph level of text.
        /// </summary>
        /// <remarks>
        /// Corresponds to the P2 rule of the Unicode bidirectional algorithm (see https://unicode.org/reports/tr9/#P2).
        /// </remarks>
        public static bool IsRtlParagraph(string text)
        {
            // Search for a strong character.
            foreach (char c in text)
            {
                BidiCharacterType bidiType = UnicodeCharacterDataResolver.GetBidiCharacterType(c);
                if ((bidiType == BidiCharacterType.R) || (bidiType == BidiCharacterType.AL))
                {
                    // Found an RTL strong character.
                    return true;
                }
                else if (bidiType == BidiCharacterType.L)
                {
                    // Found an LTR strong character.
                    return false;
                }
            }
            // No strong characters found.
            return false;
        }

        /// <summary>
        /// Reorders the runs so that they come in visual order and don't have nested LTR/RTL ranges.
        /// </summary>
        /// <remarks>
        /// Uses the reordering part of the Unicode bidirectional algorithm, described here:
        /// http://www.unicode.org/reports/tr9/#L2
        /// </remarks>
        public static void ArrangeInVisualOrder(BidiRun[] runs)
        {
            // We use zero paragraph embedding level that corresponds to LTR paragraph direction, because our renderers
            // move from left to right when they populate the APS model with glyphs.
            FlatternEmbeddingLevels(runs, 0);
        }

        /// <summary>
        /// Processes text with the Unicode bidirectional algorithm.
        /// </summary>
        /// <param name="sourceRuns">Runs of text to process.</param>
        /// <param name="isRtlParagraph">
        /// Indicates the direction of the paragraph that the text belongs to.
        /// <c>false</c> - left-to-right (LTR), <c>true</c> - right-to-left (RTL).
        /// </param>
        /// <param name="isVisuallyOrdered"></param>
        /// <param name="convertToMsWordOrder">
        /// Indicates whether the resulting runs must be rearranged in order required by MS Word.
        /// If this flag is <c>false</c>, the algorithm will split the text into runs as described in the specification.
        /// If this flag is <c>true</c>, the resulting runs will be additionaly processed to put them into the document model
        /// (embedded RTL fragments will be reversed and level of numeric runs will be decreased).
        /// </param>
        /// <returns>The text split into an array of runs by bidirectional embedding level.</returns>
        private BidiAlgorithm(BidiSourceRun[] sourceRuns, bool isRtlParagraph, bool isVisuallyOrdered, bool convertToMsWordOrder)
            : this(sourceRuns, isRtlParagraph, isVisuallyOrdered, convertToMsWordOrder, false, false)
        {
            // Empty constructor.
        }

        /// <param name="numbersTakePrecedingLevel">
        /// Indicates whether numbers get the embedding level of the preceding text, see <see cref="ApplyToFieldResult"/>.
        /// </param>
        /// <param name="keepLogicalOrder">
        /// Indicates whether runs in MS Word order keep their logical order, see <see cref="ApplyToInsertedText"/>.
        /// </param>
        private BidiAlgorithm(BidiSourceRun[] sourceRuns, bool isRtlParagraph, bool isVisuallyOrdered, bool convertToMsWordOrder,
            bool numbersTakePrecedingLevel, bool keepLogicalOrder)
        {
            mConvertVisualToLogicalOrder = isVisuallyOrdered;
            mConvertToMsWordOrder = convertToMsWordOrder;
            mNumbersTakePrecedingLevel = numbersTakePrecedingLevel;
            mKeepLogicalOrder = keepLogicalOrder;
            mIsRtlParagraph = isRtlParagraph;

            // Set the paragraph embedding level.
            // WORDSNET-7347 : Visually ordered text is an RTL text which includes some LTR fragments,
            // so it should be processed as an RTL text by the bidirectional algorithm.
            mParagraphEmbeddingLevel = (isRtlParagraph || mConvertVisualToLogicalOrder) ? 1 : 0;

            // If text is in visual order, its runs are also in visual order.
            // To convert visually ordered text of an RTL paragraph to logical order, we need to reverse the order of the runs.
            bool reverseRunOrder = (mConvertVisualToLogicalOrder && isRtlParagraph);

            Initialize(sourceRuns, reverseRunOrder);
        }

        /// <summary>
        /// Fills data structures used by the Unicode bidirectional algorithm.
        /// </summary>
        private void Initialize(BidiSourceRun[] sourceRuns, bool reverseRunOrder)
        {
            Debug.Assert(!mAlgorithmIsApplied);

            // Calculate the text length.
            BidiLevelList activeLevels = new BidiLevelList();
            int textLength = 0;
            for (int i = 0; i < sourceRuns.Length; i++)
            {
                BidiSourceRun run = sourceRuns[i];
                textLength += run.Text.Length;
                textLength += GetTransitionControlCharacters(activeLevels, run.Levels).Length;
                activeLevels = run.Levels;
            }
            textLength += GetTrailingControlCharacters(activeLevels).Length;

            // Allocate space for data structures.
            mData = new long[textLength];

            // Fill the data required by the algorithm.
            activeLevels = new BidiLevelList();
            int charIndex = 0;
            for (int i = 0; i < sourceRuns.Length; i++)
            {
                int runIndex = (reverseRunOrder)
                    ? sourceRuns.Length - i - 1
                    : i;
                BidiSourceRun run = sourceRuns[runIndex];

                // Write transition bidi control characters.
                foreach (char controlChar in GetTransitionControlCharacters(activeLevels, run.Levels))
                {
                    InitializeChar(charIndex, controlChar, runIndex);
                    ++charIndex;
                }
                activeLevels = run.Levels;

                // Write the run text.
                for (int j = 0; j < run.Text.Length; j++)
                {
                    InitializeChar(charIndex, run.Text[j], runIndex, run.UseHebrewNumberSeparators, run.IgnoreBidiTypeET);
                    ++charIndex;
                }
            }
            // Write trailing bidi control characters.
            foreach (char controlChar in GetTrailingControlCharacters(activeLevels))
            {
                InitializeChar(charIndex, controlChar, sourceRuns.Length - 1);
                ++charIndex;
            }
        }

        /// <summary>
        /// Gets Unicode control characters needed to change from one stack of bidi levels to another.
        /// </summary>
        private static char[] GetTransitionControlCharacters(BidiLevelList fromLevels, BidiLevelList toLevels)
        {
            Debug.Assert(fromLevels != null);
            Debug.Assert(toLevels != null);

            // Count the number of matched levels.
            int matchCount = 0;
            while ((matchCount < fromLevels.Length) &&
                (matchCount < toLevels.Length) &&
                (fromLevels[matchCount] == toLevels[matchCount]))
            {
                ++matchCount;
            }

            int resultLength = (fromLevels.Length - matchCount) + (toLevels.Length - matchCount);
            char[] result = new char[resultLength];
            int resultIndex = 0;

            // Pop all previous unmatched levels.
            for (int j = matchCount; j < fromLevels.Length; j++)
            {
                result[resultIndex] = BidiChars.PDF;
                ++resultIndex;
            }

            // Open new unmatched levels.
            for (int j = matchCount; j < toLevels.Length; j++)
            {
                result[resultIndex] = GetOpeningControlChar(toLevels[j]);
                ++resultIndex;
            }

            return result;
        }

        /// <summary>
        /// Gets a Unicode bidi control character that opens the specified bidi level.
        /// </summary>
        private static char GetOpeningControlChar(BidiLevel level)
        {
            switch (level)
            {
                case BidiLevel.EmbedLtr:
                    return BidiChars.LRE;
                case BidiLevel.EmbedRtl:
                    return BidiChars.RLE;
                default:
                    throw new ArgumentOutOfRangeException("level");
            }
        }

        /// <summary>
        /// Gets Unicode control characters needed to close all of the specified bidi levels.
        /// </summary>
        private static char[] GetTrailingControlCharacters(BidiLevelList levels)
        {
            Debug.Assert(levels != null);
            return GetTransitionControlCharacters(levels, new BidiLevelList());
        }

        private void InitializeChar(int index, char c, int sourceRunIndex)
        {
            InitializeChar(index, c, sourceRunIndex, true, false);
        }

        private void InitializeChar(int index, char c, int sourceRunIndex, bool useHebrewSeparators, bool ignoreBidiTypeET)
        {
            SetChar(index, c);

            BidiCharacterType bidiType = UnicodeCharacterDataResolver.GetBidiCharacterType(c);

            if (mIsRtlParagraph && bidiType == BidiCharacterType.ET && ignoreBidiTypeET)
            {
                bidiType = BidiCharacterType.ON;
            }

            SetBidiType(index, bidiType);
            SetEmbeddingLevel(index, 0);
            SetSourceRunIndex(index, sourceRunIndex);
            SetUseHebrewSeparators(index, useHebrewSeparators);
        }

        private char GetChar(int index)
        {
            return (char)GetFieldValue(index, CharFieldIndex);
        }

        private void SetChar(int index, char c)
        {
            SetFieldValue(index, CharFieldIndex, c);
        }

        private BidiCharacterType GetBidiType(int index)
        {
            return (BidiCharacterType)GetFieldValue(index, BidiTypeFieldIndex);
        }

        private void SetBidiType(int index, BidiCharacterType bidiCharacterType)
        {
            SetFieldValue(index, BidiTypeFieldIndex, (long)bidiCharacterType);
        }

        private int GetEmbeddingLevel(int index)
        {
            return (int)GetFieldValue(index, EmbeddingLevelFieldIndex);
        }

        private void SetEmbeddingLevel(int index, int embeddingLevel)
        {
            SetFieldValue(index, EmbeddingLevelFieldIndex, (long)embeddingLevel);
        }

        private bool GetRequiresHebrewLocale(int index)
        {
            return GetFieldValue(index, RequiresHebrewLocaleFieldIndex) != 0;
        }

        private void SetRequiresHebrewLocale(int index, bool value)
        {
            SetFieldValue(index, RequiresHebrewLocaleFieldIndex, (value) ? 1L : 0L);
        }

        private bool GetUseHebrewSeparators(int index)
        {
            return GetFieldValue(index, UseHebrewSeparatorsFieldIndex) != 0;
        }

        private void SetUseHebrewSeparators(int index, bool value)
        {
            SetFieldValue(index, UseHebrewSeparatorsFieldIndex, (value) ? 1L : 0L);
        }

        private int GetSourceRunIndex(int index)
        {
            return (int)GetFieldValue(index, SourceRunIndexFieldIndex);
        }

        private void SetSourceRunIndex(int index, int sourceRunIndex)
        {
            SetFieldValue(index, SourceRunIndexFieldIndex, (long)sourceRunIndex);
        }

        private long GetFieldValue(int index, int fieldIndex)
        {
#if JAVA
            //JAVA-changed:
            return (mData[index] & gFieldMasks[fieldIndex]) >>> G_FIELD_SHIFTS[fieldIndex];
#else
            // Emulation of unsigned right shift.
            return (long)(((ulong)(mData[index] & gFieldMasks[fieldIndex])) >> gFieldShifts[fieldIndex]);
#endif
        }

        private void SetFieldValue(int index, int fieldIndex, long value)
        {
            // We are packing a value into a limited-length field. Let's make sure the value actually fits the field and we
            // don't clear any significant value bits by applying the mask. All value bits outside the mask should be zero.
            // If the value don't fit the target field, the field should be resized.
            Debug.Assert((value & (~(gFieldMasks[fieldIndex] >> gFieldShifts[fieldIndex]))) == 0);

            long oldValue = mData[index];
            long newFieldValue = (value << gFieldShifts[fieldIndex]) & gFieldMasks[fieldIndex];
            // Re-pack data. Merge the masked value with other fields. The code is taken from here:
            // https://graphics.stanford.edu/~seander/bithacks.html#MaskedMerge
            mData[index] = oldValue ^ ((oldValue ^ newFieldValue) & gFieldMasks[fieldIndex]);
        }

        /// <summary>
        /// Applies the Unicode bidirectional algorithm to the text.
        /// </summary>
        private void Apply()
        {
            // The bidirectional algorithm must be applied to the text only once.
            Debug.Assert(!mAlgorithmIsApplied);
            if (mAlgorithmIsApplied)
            {
                return;
            }

            ResolveExplicitLevels();

            // X10. The remaining rules are applied to each sequence of characters at the same level.
            List<Sequence> sequences = new List<Sequence>();
            int start = 0;
            while (start < mData.Length)
            {
                int level = GetEmbeddingLevel(start);

                int limit = start + 1;
                while ((limit < mData.Length) && (GetEmbeddingLevel(limit) == level))
                {
                    ++limit;
                }

                int prevLevel = mParagraphEmbeddingLevel;
                for (int i = start - 1; i >= 0; i--)
                {
                    if (GetBidiType(i) != BidiCharacterType.BN)
                    {
                        prevLevel = GetEmbeddingLevel(i);
                        break;
                    }
                }

                int nextLevel = mParagraphEmbeddingLevel;
                for (int i = limit; i < mData.Length; i++)
                {
                    if (GetBidiType(i) != BidiCharacterType.BN)
                    {
                        nextLevel = GetEmbeddingLevel(i);
                        break;
                    }
                }

                BidiCharacterType sor = GetDirectionOfLevel(Math.Max(prevLevel, level));
                BidiCharacterType eor = GetDirectionOfLevel(Math.Max(nextLevel, level));

                sequences.Add(new Sequence(start, limit, sor, eor, level));
                start = limit;
            }
            foreach (Sequence sequence in sequences)
            {
                ResolveWeakTypes(sequence);
                ResolveNeutralTypes(sequence);
            }

            ResolveImplicitLevels();

            if (mNumbersTakePrecedingLevel)
            {
                PutNumbersOnPrecedingLevel();
            }

            ResolveSeparators();

            if (mConvertVisualToLogicalOrder)
            {
                ConvertVisualToLogicalOrder();
            }

            if (mConvertToMsWordOrder)
            {
                AdjustLevelOfNumericRuns();
            }

            // Set the flag to prevent repeated application of bidirectional algorithm.
            mAlgorithmIsApplied = true;
        }

        /// <summary>
        /// Resolves the explicit embedding levels of the characters (rules X1-X9).
        /// </summary>
        /// <remarks>
        /// Embedding, override and PDF characters and characters of the BN class stay in the text: they get the level
        /// of the last character that got a level of its own and become BN, as section 5.2 of the algorithm
        /// ("Retaining BNs and Explicit Formatting Characters") describes.
        /// </remarks>
        private void ResolveExplicitLevels()
        {
            // The current embedding: its level and its directional override (L or R, or ON when there is none).
            int currentLevel = mParagraphEmbeddingLevel;
            BidiCharacterType currentOverride = BidiCharacterType.ON;

            // The embeddings enclosing the current one, the innermost last. Every item packs a level and an override.
            IntList enclosingEmbeddings = new IntList();

            // The level for retained formatting characters.
            int lastOwnLevel = mParagraphEmbeddingLevel;

            for (int i = 0; i < mData.Length; i++)
            {
                BidiCharacterType bidiType = GetBidiType(i);

                if (bidiType == BidiCharacterType.B)
                {
                    // X8. A paragraph separator gets the paragraph level and ends all embeddings and overrides.
                    SetEmbeddingLevel(i, mParagraphEmbeddingLevel);
                    currentLevel = mParagraphEmbeddingLevel;
                    currentOverride = BidiCharacterType.ON;
                    enclosingEmbeddings.Clear();
                    continue;
                }

                if (IsEmbeddingStart(bidiType))
                {
                    // X2-X5. Start an embedding one or two levels higher: at an odd level for RLE and RLO, at an even
                    // level for LRE and LRO. An embedding that would go too deep is ignored.
                    bool isRtl = (bidiType == BidiCharacterType.RLE) || (bidiType == BidiCharacterType.RLO);
                    int maxEnclosingLevel = isRtl
                        ? MaxLevelBelowRtlEmbedding
                        : MaxLevelBelowLtrEmbedding;
                    if (currentLevel <= maxEnclosingLevel)
                    {
                        enclosingEmbeddings.Add((currentLevel << 8) | (int)currentOverride);

                        currentLevel = isRtl
                            ? (currentLevel + 1) | 1
                            : (currentLevel + 2) & ~1;

                        if (bidiType == BidiCharacterType.RLO)
                            currentOverride = BidiCharacterType.R;
                        else if (bidiType == BidiCharacterType.LRO)
                            currentOverride = BidiCharacterType.L;
                        else
                            currentOverride = BidiCharacterType.ON;
                    }
                }
                else if ((bidiType == BidiCharacterType.PDF) && (enclosingEmbeddings.Count > 0))
                {
                    // X7. PDF returns to the enclosing embedding, if there is one.
                    int enclosing = enclosingEmbeddings[enclosingEmbeddings.Count - 1];
                    enclosingEmbeddings.RemoveAt(enclosingEmbeddings.Count - 1);
                    currentLevel = enclosing >> 8;
                    currentOverride = (BidiCharacterType)(enclosing & 0xFF);
                }

                if (IsEmbeddingStart(bidiType) || (bidiType == BidiCharacterType.PDF) || (bidiType == BidiCharacterType.BN))
                {
                    // Retained formatting character (X9 removes it in the plain algorithm).
                    SetEmbeddingLevel(i, lastOwnLevel);
                    SetBidiType(i, BidiCharacterType.BN);
                }
                else
                {
                    // X6. Any other character gets the current level and, under an override, the override direction.
                    SetEmbeddingLevel(i, currentLevel);
                    lastOwnLevel = currentLevel;
                    if (currentOverride != BidiCharacterType.ON)
                        SetBidiType(i, currentOverride);
                }
            }
        }

        /// <summary>
        /// Resolves the weak types of a level run (rules W1-W7).
        /// </summary>
        /// <remarks>
        /// Retained BN characters are skipped when the rules look for adjacent characters, and they join the numbers,
        /// terminators and separators next to them.
        /// </remarks>
        private void ResolveWeakTypes(Sequence sequence)
        {
            ResolveNonspacingMarks(sequence);
            ResolveEuropeanNumbersAfterArabicLetters(sequence);
            ReplaceTypes(sequence, BidiCharacterType.AL, BidiCharacterType.R); // W3
            ResolveSeparatorsBetweenNumbers(sequence);
            ResolveTerminatorsNextToEuropeanNumbers(sequence);
            ResolveRemainingSeparatorsAndTerminators(sequence);
            ResolveEuropeanNumbersAfterLeftToRightText(sequence);
        }

        /// <summary>
        /// W1. A nonspacing mark takes the type of the character before it, or the start-of-sequence type.
        /// </summary>
        private void ResolveNonspacingMarks(Sequence sequence)
        {
            BidiCharacterType typeBefore = sequence.StartOfSequence;
            for (int i = sequence.Start; i < sequence.Limit; i++)
            {
                BidiCharacterType bidiType = GetBidiType(i);
                if (bidiType == BidiCharacterType.NSM)
                {
                    SetBidiType(i, typeBefore);
                }
                else if (bidiType != BidiCharacterType.BN)
                {
                    typeBefore = bidiType;
                }
            }
        }

        /// <summary>
        /// W2. A European number preceded by an Arabic letter (the closest strong character before it) is an Arabic number.
        /// </summary>
        private void ResolveEuropeanNumbersAfterArabicLetters(Sequence sequence)
        {
            BidiCharacterType lastStrongType = sequence.StartOfSequence;
            for (int i = sequence.Start; i < sequence.Limit; i++)
            {
                BidiCharacterType bidiType = GetBidiType(i);
                if ((bidiType == BidiCharacterType.L) || (bidiType == BidiCharacterType.R) || (bidiType == BidiCharacterType.AL))
                {
                    lastStrongType = bidiType;
                }
                else if ((bidiType == BidiCharacterType.EN) && (lastStrongType == BidiCharacterType.AL))
                {
                    SetBidiType(i, BidiCharacterType.AN);
                }
            }
        }

        /// <summary>
        /// W4. A single European separator between two European numbers, or a single common separator between two numbers
        /// of the same type, becomes part of the numbers.
        /// </summary>
        /// <remarks>
        /// In a right-to-left paragraph '+', '-' and '/' join numbers only if all the characters involved allow it
        /// (see <see cref="BidiSourceRun.UseHebrewNumberSeparators"/>).
        /// </remarks>
        private void ResolveSeparatorsBetweenNumbers(Sequence sequence)
        {
            for (int i = sequence.Start + 1; i < sequence.Limit - 1; i++)
            {
                BidiCharacterType separatorType = GetBidiType(i);
                if ((separatorType != BidiCharacterType.ES) && (separatorType != BidiCharacterType.CS))
                    continue;

                int numberBefore = FindNonBoundaryNeutral(i - 1, -1, sequence);
                int numberAfter = FindNonBoundaryNeutral(i + 1, 1, sequence);
                if ((numberBefore < 0) || (numberAfter < 0))
                    continue;

                BidiCharacterType numberType = GetBidiType(numberBefore);
                bool isSeparatorOfNumberType = (numberType == BidiCharacterType.EN) ||
                    ((numberType == BidiCharacterType.AN) && (separatorType == BidiCharacterType.CS));
                if (!isSeparatorOfNumberType || (GetBidiType(numberAfter) != numberType))
                    continue;

                if (mIsRtlParagraph && IsHebrewNumberSeparator(GetChar(i)) && !UseHebrewSeparators(numberBefore, numberAfter))
                    continue;

                SetBidiTypes(numberBefore + 1, numberAfter, numberType);
            }
        }

        /// <summary>
        /// Returns <c>true</c>, if all characters in the specified inclusive range may use Hebrew number separators.
        /// </summary>
        private bool UseHebrewSeparators(int first, int last)
        {
            for (int i = first; i <= last; i++)
            {
                if (!GetUseHebrewSeparators(i))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// W5. A sequence of European terminators next to a European number becomes part of the number.
        /// </summary>
        private void ResolveTerminatorsNextToEuropeanNumbers(Sequence sequence)
        {
            int i = sequence.Start;
            while (i < sequence.Limit)
            {
                BidiCharacterType bidiType = GetBidiType(i);
                if ((bidiType != BidiCharacterType.ET) && (bidiType != BidiCharacterType.BN))
                {
                    ++i;
                    continue;
                }

                int end = i;
                bool hasTerminator = false;
                while ((end < sequence.Limit) &&
                    ((GetBidiType(end) == BidiCharacterType.ET) || (GetBidiType(end) == BidiCharacterType.BN)))
                {
                    hasTerminator |= GetBidiType(end) == BidiCharacterType.ET;
                    ++end;
                }

                // The start-of-sequence and end-of-sequence types are never European numbers.
                bool isNextToNumber = ((i > sequence.Start) && (GetBidiType(i - 1) == BidiCharacterType.EN)) ||
                    ((end < sequence.Limit) && (GetBidiType(end) == BidiCharacterType.EN));
                if (hasTerminator && isNextToNumber)
                    SetBidiTypes(i, end, BidiCharacterType.EN);

                i = end;
            }
        }

        /// <summary>
        /// W6. Separators and terminators that are left become other neutrals.
        /// </summary>
        private void ResolveRemainingSeparatorsAndTerminators(Sequence sequence)
        {
            int i = sequence.Start;
            while (i < sequence.Limit)
            {
                if (!IsSeparatorTerminatorOrBoundaryNeutral(GetBidiType(i)))
                {
                    ++i;
                    continue;
                }

                // Retained BN characters are resolved together with adjacent separators and terminators, if there are any.
                int end = i;
                bool hasSeparatorOrTerminator = false;
                while ((end < sequence.Limit) && IsSeparatorTerminatorOrBoundaryNeutral(GetBidiType(end)))
                {
                    hasSeparatorOrTerminator |= GetBidiType(end) != BidiCharacterType.BN;
                    ++end;
                }

                if (hasSeparatorOrTerminator)
                    SetBidiTypes(i, end, BidiCharacterType.ON);

                i = end;
            }
        }

        /// <summary>
        /// W7. A European number preceded by left-to-right text (the closest strong character before it) becomes L.
        /// </summary>
        private void ResolveEuropeanNumbersAfterLeftToRightText(Sequence sequence)
        {
            BidiCharacterType lastStrongType = sequence.StartOfSequence;
            for (int i = sequence.Start; i < sequence.Limit; i++)
            {
                BidiCharacterType bidiType = GetBidiType(i);
                if ((bidiType == BidiCharacterType.L) || (bidiType == BidiCharacterType.R))
                {
                    lastStrongType = bidiType;
                }
                else if ((bidiType == BidiCharacterType.EN) && (lastStrongType == BidiCharacterType.L))
                {
                    SetBidiType(i, BidiCharacterType.L);
                }
            }
        }

        /// <summary>
        /// Resolves the neutral types of a level run (rules N1 and N2).
        /// </summary>
        /// <remarks>
        /// N1. Neutrals between two characters of the same direction take that direction; numbers count as right-to-left.
        /// N2. Other neutrals take the direction of the level run.
        /// </remarks>
        private void ResolveNeutralTypes(Sequence sequence)
        {
            int i = sequence.Start;
            while (i < sequence.Limit)
            {
                if (!IsNeutralOrBoundaryNeutral(GetBidiType(i)))
                {
                    ++i;
                    continue;
                }

                int end = i;
                while ((end < sequence.Limit) && IsNeutralOrBoundaryNeutral(GetBidiType(end)))
                {
                    ++end;
                }

                BidiCharacterType directionBefore = (i == sequence.Start)
                    ? sequence.StartOfSequence
                    : GetDirectionForNeutrals(GetBidiType(i - 1));
                BidiCharacterType directionAfter = (end == sequence.Limit)
                    ? sequence.EndOfSequence
                    : GetDirectionForNeutrals(GetBidiType(end));

                SetBidiTypes(i, end, (directionBefore == directionAfter)
                    ? directionBefore
                    : GetDirectionOfLevel(sequence.EmbeddingLevel));

                i = end;
            }
        }

        /// <summary>
        /// Returns the direction that a character of a resolved strong or number type gives to adjacent neutrals.
        /// </summary>
        private static BidiCharacterType GetDirectionForNeutrals(BidiCharacterType bidiType)
        {
            return ((bidiType == BidiCharacterType.EN) || (bidiType == BidiCharacterType.AN))
                ? BidiCharacterType.R
                : bidiType;
        }

        /// <summary>
        /// Resolves the implicit embedding levels of the characters (rules I1 and I2).
        /// </summary>
        /// <remarks>
        /// I1. On an even level, right-to-left characters go one level up and numbers go two levels up.
        /// I2. On an odd level, left-to-right characters and numbers go one level up.
        /// </remarks>
        private void ResolveImplicitLevels()
        {
            for (int i = 0; i < mData.Length; i++)
            {
                BidiCharacterType bidiType = GetBidiType(i);
                bool isNumber = (bidiType == BidiCharacterType.EN) || (bidiType == BidiCharacterType.AN);
                int level = GetEmbeddingLevel(i);

                int increase;
                if ((level % 2) == 0)
                {
                    if (bidiType == BidiCharacterType.R)
                        increase = 1;
                    else if (isNumber)
                        increase = 2;
                    else
                        increase = 0;
                }
                else
                {
                    increase = ((bidiType == BidiCharacterType.L) || isNumber)
                        ? 1
                        : 0;
                }

                if (increase > 0)
                    SetEmbeddingLevel(i, level + increase);
            }
        }

        /// <summary>
        /// Replaces the specified type with another one within the level run.
        /// </summary>
        private void ReplaceTypes(Sequence sequence, BidiCharacterType oldType, BidiCharacterType newType)
        {
            for (int i = sequence.Start; i < sequence.Limit; i++)
            {
                if (GetBidiType(i) == oldType)
                    SetBidiType(i, newType);
            }
        }

        /// <summary>
        /// Sets the type of the characters from start (inclusive) to end (exclusive).
        /// </summary>
        private void SetBidiTypes(int start, int end, BidiCharacterType bidiType)
        {
            for (int i = start; i < end; i++)
            {
                SetBidiType(i, bidiType);
            }
        }

        /// <summary>
        /// Starting from the specified index and moving in the specified direction (1 or -1), finds the first character
        /// of the level run that is not a retained BN character. Returns -1, if there is none.
        /// </summary>
        private int FindNonBoundaryNeutral(int index, int step, Sequence sequence)
        {
            for (int i = index; (i >= sequence.Start) && (i < sequence.Limit); i += step)
            {
                if (GetBidiType(i) != BidiCharacterType.BN)
                    return i;
            }
            return -1;
        }

        /// <summary>
        /// Indicates whether the embedding levels of separators and of whitespace before them and at the end of the text are
        /// reset to the paragraph level (rule L1).
        /// </summary>
        /// <remarks>
        /// Rule L1 prepares a line for display. Text that is inserted into the document model as runs
        /// (<see cref="ApplyToInsertedText"/>, <see cref="ApplyToFieldResult"/>) keeps the levels of these characters.
        /// </remarks>
        private bool AppliesRuleL1
        {
            get { return !mKeepLogicalOrder && !mNumbersTakePrecedingLevel; }
        }

        /// <summary>
        /// Gives every character resolved as a European or Arabic number the embedding level of the character before it,
        /// or the paragraph embedding level if there is none.
        /// </summary>
        private void PutNumbersOnPrecedingLevel()
        {
            int precedingLevel = mParagraphEmbeddingLevel;
            for (int i = 0; i < mData.Length; i++)
            {
                BidiCharacterType bidiType = GetBidiType(i);
                if ((bidiType == BidiCharacterType.EN) || (bidiType == BidiCharacterType.AN))
                {
                    SetEmbeddingLevel(i, precedingLevel);
                }
                else
                {
                    precedingLevel = GetEmbeddingLevel(i);
                }
            }
        }

        /// <summary>
        /// 3.4 Reset the embedding level of segment and paragraph separator characters (rule L1).
        /// </summary>
        /// <remarks>
        /// See  http://unicode.org/reports/tr9/#L1
        /// </remarks>
        private void ResolveSeparators()
        {
            // Reset the embedding level of any sequence of whitespace characters or control characters
            // preceding a segment separator or paragraph separator to the paragraph embedding level.
            int lastNonWhitespaceLevel = mParagraphEmbeddingLevel;
            for (int i = 0; i < mData.Length; i++)
            {
                BidiCharacterType originalBidiType = UnicodeCharacterDataResolver.GetBidiCharacterType(GetChar(i));
                if (AppliesRuleL1 &&
                    ((originalBidiType == BidiCharacterType.B) || (originalBidiType == BidiCharacterType.S)))
                {
                    // Reset the embedding level of the separator character.
                    SetEmbeddingLevel(i, mParagraphEmbeddingLevel);

                    // Reset the embedding levels of preceding whitespace and control characters.
                    for (int j = i - 1; j >= 0; j--)
                    {
                        BidiCharacterType t = UnicodeCharacterDataResolver.GetBidiCharacterType(GetChar(j));
                        if ((t == BidiCharacterType.WS) ||
                            (t == BidiCharacterType.BN) ||
                            IsControlChar(GetChar(j)))
                        {
                            SetEmbeddingLevel(j, mParagraphEmbeddingLevel);
                        }
                        else
                        {
                            break;
                        }
                    }
                }

                // Resolve bidi control characters and BN to the level of the preceding character if there is one,
                // and otherwise to the base level. This step is needed because our implementation does not remove
                // bidi control characters after explicit level resolution.
                if (IsControlChar(GetChar(i)) || (originalBidiType == BidiCharacterType.BN))
                {
                    SetEmbeddingLevel(i, lastNonWhitespaceLevel);
                }
                else
                {
                    lastNonWhitespaceLevel = GetEmbeddingLevel(i);
                }
            }

            if (!AppliesRuleL1)
            {
                return;
            }

            // Reset the embedding level of any sequence of whitespace characters or control characters at the end of the line
            // to the paragraph embedding level.
            for (int j = mData.Length - 1; j >= 0; j--)
            {
                BidiCharacterType t = UnicodeCharacterDataResolver.GetBidiCharacterType(GetChar(j));
                if ((t == BidiCharacterType.WS) ||
                    (t == BidiCharacterType.BN) ||
                    IsControlChar(GetChar(j)))
                {
                    SetEmbeddingLevel(j, mParagraphEmbeddingLevel);
                }
                else
                {
                    break;
                }
            }
        }

        /// <summary>
        /// Converts visually ordered text into logical order.
        /// </summary>
        /// <remarks>
        /// To convert the text we split it into LTR and RTL fragments and then reverse the order of the fragments
        /// and reverse text of RTL fragmens. We use the Unicode bidirectional algorithm (UBA) to split the text.
        /// </remarks>
        private void ConvertVisualToLogicalOrder()
        {
            // A temporary array used to store reversed text.
            long[] convertedData = new long[mData.Length];

            // The embedding levels of the text has already been calculated. We process runs of same embedding level.
            int runStartIndex = 0;
            int runLength = 0;
            int runEmbeddingLevel = -1;
            // An additional imaginary end-of-array character is used as a boundary of the last run.
            for (int i = 0; i < mData.Length + 1; i++)
            {
                int currentEmbeddingLevel = (i < mData.Length)
                    ? GetEmbeddingLevel(i)
                    : -1; // Embedding level of the last end-of-array imaginary character.

                if (currentEmbeddingLevel != runEmbeddingLevel)
                {
                    if (runLength > 0)
                    {
                        // If the current run has RTL direction, reverse its text. We will throw the original data array away,
                        // so we can reverse and mirror characters in place.
                        bool isRtlRun = ((runEmbeddingLevel % 2) == 1);
                        if (isRtlRun)
                        {
                            Array.Reverse(mData, runStartIndex, runLength);

                            // Reversing text also requires some of characters to be replaced with their mirrored counterparts
                            // (for example, brackets).
                            for (int j = runStartIndex; j < (runStartIndex + runLength); j++)
                            {
                                char originalChar = GetChar(j);
                                char mirroredChar = BidiCharacterMirrorResolver.GetBidiCharacterMirror(originalChar);
                                if (mirroredChar != originalChar)
                                {
                                    SetChar(j, mirroredChar);
                                }
                            }
                        }

                        // To reverse the order of all runs we write them from the end to the beginning of the temporary arrays.
                        int destinationIndex = mData.Length - i;
                        Array.Copy(mData, runStartIndex, convertedData, destinationIndex, runLength);
                    }
                    runEmbeddingLevel = currentEmbeddingLevel;
                    runStartIndex = i;
                    runLength = 0;
                }
                ++runLength;
            }

            // Replace the text with its reordered variant.
            mData = convertedData;
        }

        /// <summary>
        /// Adjust the embedding level of runs containing numbers as required by MS Word.
        /// </summary>
        /// <remarks>
        /// The Unicode bidirectional algorithm increases the embedding level of numeric runs in RTL context to make sure
        /// the numbers are rendered in left-to-right direction. However, this offset is not needed when we write RTL text
        /// with numbers to MS Word, because Word correctly processes numbers in RTL context. In this method, we put numeric
        /// runs into one of adjacent runs by decreasing the number's embedding level. Of two adjacent runs we choose the one
        /// with higher embedding level (however, the run's embedding level must not be higher than that
        /// of the numeric run itself).
        /// </remarks>
        private void AdjustLevelOfNumericRuns()
        {
            // Split the text into runs of same embedding level and examine each run to find numbers.
            int rangeStart = 0;
            int rangeLength = 0;
            int previousRunEmbeddingLevel = -1;
            int runEmbeddingLevel = -1;
            bool runContainsDigits = false;
            bool runContainsLetters = false;
            bool runContainsHebrewNumberSeparators = false;
            // Here we scan one character past the text. An imaginary end-of-array character bounds the last run and allows
            // to process it inside the main loop thus reducing the code duplication.
            for (int i = 0; i < mData.Length + 1; i++)
            {
                char currentChar;
                int currentEmbeddingLevel;
                if (i < mData.Length)
                {
                    currentChar = GetChar(i);
                    currentEmbeddingLevel = GetEmbeddingLevel(i);
                }
                else
                {
                    // Properties of the imaginary end-of-array character.
                    currentChar = BidiChars.NotAChar;
                    currentEmbeddingLevel = -1;
                }

                // Control characters are ignored.
                if (IsControlChar(currentChar))
                {
                    continue;
                }

                // The end of current run is reached. Let's process the run.
                if (currentEmbeddingLevel != runEmbeddingLevel)
                {
                    // If the current run contains a number, we need to correct its embedding level.
                    if (runContainsDigits && (!runContainsLetters))
                    {
                        // Calculate adjacent run levels.
                        int leadingLevel = Math.Min(runEmbeddingLevel, previousRunEmbeddingLevel);
                        int trailingLevel = Math.Min(runEmbeddingLevel, currentEmbeddingLevel);
                        int maxAdjacentLevel = Math.Max(leadingLevel, trailingLevel);

                        // Calculate the new level of the numeric run.
                        // If there are no adjacent runs, keep the number's embedding level unchanged.
                        int adjustedEmbeddingLevel = (maxAdjacentLevel >= 0)
                            ? Math.Min(maxAdjacentLevel, runEmbeddingLevel)
                            : runEmbeddingLevel;

                        // Correct the embedding level of the current run if it has changed.
                        if (adjustedEmbeddingLevel != runEmbeddingLevel)
                        {
                            for (int j = 0; j < rangeLength; j++)
                            {
                                SetEmbeddingLevel(rangeStart + j, adjustedEmbeddingLevel);
                            }
                        }

                        // If needed, mark run as containing Hebrew number separators.
                        bool isRtlRun = (adjustedEmbeddingLevel % 2) == 1;
                        if (isRtlRun && runContainsHebrewNumberSeparators)
                        {
                            for (int j = 0; j < rangeLength; j++)
                            {
                                SetRequiresHebrewLocale(rangeStart + j, true);
                            }
                        }
                    }

                    // Start a new run.
                    previousRunEmbeddingLevel = runEmbeddingLevel;
                    runEmbeddingLevel = currentEmbeddingLevel;
                    rangeStart = i;
                    rangeLength = 0;
                    runContainsDigits = false;
                    runContainsLetters = false;
                    runContainsHebrewNumberSeparators = false;
                }

                // Append the current character to the current run.
                ++rangeLength;

                // Numeric runs always have left-to-right direction, so we can skip checks for right-to-left runs.
                bool isLtrRun = ((runEmbeddingLevel % 2) == 0);
                if (isLtrRun)
                {
                    // The BiDi type of the character might have been changed by the Bidirectional Algorithm,
                    // so we get the original type of the character.
                    BidiCharacterType originalBidiType = UnicodeCharacterDataResolver.GetBidiCharacterType(currentChar);
                    if ((originalBidiType == BidiCharacterType.EN) || (originalBidiType == BidiCharacterType.AN))
                    {
                        runContainsDigits = true;
                    }
                    // When common number separators are inside a run with a number, they are treated as a part of that number,
                    // not as separate letters.
                    //
                    // The following characters are number separators from the Unicode point of view. MS Word, however, treat
                    // them as such only if run's bidi locale is set to 'he-IL' (see ISO 29500, Annex I, Section I.2, 
                    // 'lang' element description).
                    else if (IsHebrewNumberSeparator(currentChar))
                    {
                        runContainsHebrewNumberSeparators = true;
                    }
                    // Althought Unicode defines more number separator characters (CS and ES characters types),
                    // some of them are always treated as neutral direction characters (ON) in MS Word.
                    else if ((currentChar != ',') && (currentChar != '.') && (currentChar != ':') && (currentChar != '\u060C'))
                    {
                        // Here letters are all characters except digits and number separators (all characters that cannot be
                        // a part of a number).
                        runContainsLetters = true;
                    }
                }
            }
        }

        /// <summary>
        /// Gets runs reordered by the Unicode bidirectional algorithm.
        /// </summary>
        private BidiRun[] GetResult()
        {
            // Before getting the result, the text must be processed by the bidirectional algorithm.
            Debug.Assert(mAlgorithmIsApplied);
            if (!mAlgorithmIsApplied)
            {
                return new BidiRun[0];
            }

            List<BidiRun> resultRuns = new List<BidiRun>();

            // Create a mask that filters all character properties relevant to run splitting. By using this mask we can get
            // all the properties at once and store them together in order to simplify their comparison and copying.
            long propertiesMask = gFieldMasks[EmbeddingLevelFieldIndex] |
                gFieldMasks[SourceRunIndexFieldIndex] |
                gFieldMasks[RequiresHebrewLocaleFieldIndex];

            long rangeCharProperties = 0;
            int rangeStartIndex = 0;
            StringBuilder rangeText = new StringBuilder();
            // Here we scan one character past the end of text. The extra end-of-text character closes the last run and allows
            // to process it inside the loop thus reducing the code duplication.
            for (int i = 0; i <= mData.Length; i++)
            {
                char currentChar = (i < mData.Length)
                    ? GetChar(i)
                    : BidiChars.NotAChar; // An arbitrary non-control character. It won't be written to the result anyway.

                // Skip normal control characters.
                // The end-of-text character is guaranteed to be non-control and it is never skipped.
                if (IsControlChar(currentChar))
                {
                    continue;
                }

                // Get all relevant character properties.
                // Make sure properties of the end-of-text character differ from properties of the preceding character
                // in order to close the last run.
                long currentCharProperties = (i >= mData.Length)
                    ? ~rangeCharProperties
                    : mData[i] & propertiesMask;

                if (currentCharProperties != rangeCharProperties)
                {
                    if (rangeText.Length > 0)
                    {
                        resultRuns.Add(new BidiRun(rangeText.ToString(), GetEmbeddingLevel(rangeStartIndex),
                            GetSourceRunIndex(rangeStartIndex), GetRequiresHebrewLocale(rangeStartIndex)));
                    }
                    rangeCharProperties = currentCharProperties;
                    rangeStartIndex = i;
                    rangeText.Length = 0;
                }
                rangeText.Append(currentChar);
            }

            BidiRun[] result = resultRuns.ToArray();
            if (mConvertToMsWordOrder)
            {
                if (mKeepLogicalOrder)
                {
                    ReverseIfDirectionDiffers(result, mParagraphEmbeddingLevel);
                }
                else
                {
                    FlatternEmbeddingLevels(result, mParagraphEmbeddingLevel);
                }
            }
            return result;
        }

        /// <summary>
        /// Rearranges runs in order to flattern embedding levels as required by Microsoft Word.
        /// </summary>
        /// <remarks>
        /// In MS Word, the text should be a sequence of left-to-right and right-to-left runs, without bidirectional embeddings
        /// (one run cannot be nested inside another). To flattern bidirectional embeddings, we use the reordering part
        /// of the Unicode bidirectional algorithm, described here: http://www.unicode.org/reports/tr9/#L2
        /// </remarks>
        private static void FlatternEmbeddingLevels(BidiRun[] runs, int paragraphEmbeddingLevel)
        {
            Debug.Assert(paragraphEmbeddingLevel >= 0);

            // Text that consists of bidi control characters only gives no runs.
            if (runs.Length == 0)
            {
                return;
            }

            int minEmbeddingLevel = int.MaxValue;
            int maxEmbeddingLevel = int.MinValue;
            foreach (BidiRun run in runs)
            {
                minEmbeddingLevel = Math.Min(minEmbeddingLevel, run.Level);
                maxEmbeddingLevel = Math.Max(maxEmbeddingLevel, run.Level);
            }

            Debug.Assert(minEmbeddingLevel >= 0);
            Debug.Assert(maxEmbeddingLevel >= minEmbeddingLevel);

            // Flattern nested embeddings one level at a time.
            while (maxEmbeddingLevel > minEmbeddingLevel)
            {
                int rangeStart = 0;
                int rangeLength = 0;
                // Find ranges of runs whose order should be reversed at this step.
                // An additional imaginary end-of-array run bounds the last range. This allows to process the last range
                // inside the loop and avoid code duplication.
                for (int i = 0; i <= runs.Length; i++)
                {
                    // At this step we reorder runs whose level is higher or equal the maximum allowed level.
                    bool reorderCurrentRun = (i < runs.Length) && (runs[i].Level >= maxEmbeddingLevel);

                    if (reorderCurrentRun)
                    {
                        // This run in inside a range that should be reordered.
                        if (rangeLength == 0)
                        {
                            rangeStart = i;
                        }
                        ++rangeLength;
                    }
                    else
                    {
                        // This run should not be reordered. If there is a preceding range of reorderable runs,
                        // we need to reorder them now.
                        ReverseRuns(runs, rangeStart, rangeLength);
                        rangeStart = i;
                        rangeLength = 0;
                    }
                }

                // One more level has been flatterned.
                --maxEmbeddingLevel;
            }

            // Reverse the order of the runs if implicit text direction does not match the paragraph direction.
            int textDirection = minEmbeddingLevel % 2;
            int paragraphDirection = paragraphEmbeddingLevel % 2;
            if (textDirection != paragraphDirection)
            {
                ReverseRuns(runs, 0, runs.Length);
            }
        }

        /// <summary>
        /// Reverses the order of the runs if the direction of the text, given by the lowest embedding level of the runs,
        /// differs from the paragraph direction.
        /// </summary>
        private static void ReverseIfDirectionDiffers(BidiRun[] runs, int paragraphEmbeddingLevel)
        {
            if (runs.Length <= 1)
            {
                return;
            }

            int minEmbeddingLevel = runs[0].Level;
            foreach (BidiRun run in runs)
            {
                minEmbeddingLevel = Math.Min(minEmbeddingLevel, run.Level);
            }

            if ((minEmbeddingLevel % 2) != (paragraphEmbeddingLevel % 2))
            {
                ReverseRuns(runs, 0, runs.Length);
            }
        }

        /// <summary>
        /// Reverses the specified subrange of an array of runs.
        /// </summary>
        /// <remarks>
        /// Run direction is taken into account during reordering: order of subsequent runs having same direction is not changed.
        /// For example, the array L0-R1-L2-R3 will be reordered as follows: R3-L2-R1-L0 (the letter stands for run direction
        /// and the number stands for original run index).
        /// However, the array L0-R1-R2-L3 will become L3-R1-R2-L0, because the second (R1) and the third (R2) runs have the
        /// same direction and will be processed as one.
        /// </remarks>
        private static void ReverseRuns(BidiRun[] runs, int start, int length)
        {
            Debug.Assert(start >= 0);
            Debug.Assert(start < runs.Length);

            if (length <= 1)
            {
                // Nothing to reverse.
                return;
            }

            // Reorder runs into a temporary array. We cannot just call Array.Reverse(),
            // because we have process adjacent runs having same direction in a special way.
            BidiRun[] reorderedRuns = new BidiRun[length];
            int rangeStart = start;
            int rangeLength = 0;
            int rangeDirection = -1; // Meaning of values: 0 - LTR; 1 - RTL; -1 (and any other) - none (not initialized).
            // Here we process an imaginary out-of-array element that bounds the last range.
            // This allows to process the last range inside the cycle and prevent code duplication.
            for (int i = 0; i <= length; i++)
            {
                bool sameDirection = (i < length) && ((runs[start + i].Level % 2) == rangeDirection);
                if (sameDirection)
                {
                    ++rangeLength;
                }
                else
                {
                    int destinationIndex = reorderedRuns.Length - (rangeStart - start) - rangeLength;
                    if (rangeLength == 1)
                    {
                        reorderedRuns[destinationIndex] = runs[rangeStart];
                    }
                    else if (rangeLength > 1)
                    {
                        Array.Copy(runs, rangeStart, reorderedRuns, destinationIndex, rangeLength);
                    }
                    rangeStart = start + i;
                    rangeLength = 1;
                    rangeDirection = (rangeStart < runs.Length)
                        ? runs[rangeStart].Level % 2
                        : -1;
                }
            }

            // Copy the reordered runs back to the main array.
            Array.Copy(reorderedRuns, 0, runs, start, length);
        }

        private static bool IsEmbeddingStart(BidiCharacterType bidiType)
        {
            return (bidiType == BidiCharacterType.LRE) ||
                (bidiType == BidiCharacterType.RLE) ||
                (bidiType == BidiCharacterType.LRO) ||
                (bidiType == BidiCharacterType.RLO);
        }

        private static bool IsSeparatorTerminatorOrBoundaryNeutral(BidiCharacterType bidiType)
        {
            return (bidiType == BidiCharacterType.ES) ||
                (bidiType == BidiCharacterType.ET) ||
                (bidiType == BidiCharacterType.CS) ||
                (bidiType == BidiCharacterType.BN);
        }

        private static bool IsNeutralOrBoundaryNeutral(BidiCharacterType bidiType)
        {
            return (bidiType == BidiCharacterType.WS) ||
                (bidiType == BidiCharacterType.ON) ||
                (bidiType == BidiCharacterType.B) ||
                (bidiType == BidiCharacterType.S) ||
                (bidiType == BidiCharacterType.BN);
        }

        public static bool IsControlChar(char c)
        {
            return (c == BidiChars.LRE) ||
                (c == BidiChars.RLE) ||
                (c == BidiChars.LRO) ||
                (c == BidiChars.RLO) ||
                (c == BidiChars.PDF);
        }

        private static bool IsHebrewNumberSeparator(char c)
        {
            return (c == '+') || (c == '-') || (c == '/');
        }

        /// <summary>
        /// Returns the direction of the specified embedding level: L for even levels, R for odd ones.
        /// </summary>
        private static BidiCharacterType GetDirectionOfLevel(int level)
        {
            return ((level % 2) == 0)
                ? BidiCharacterType.L
                : BidiCharacterType.R;
        }

        /// <summary>
        /// Represents a sequence of characters having same embedding level.
        /// </summary>
        private class Sequence
        {
            internal Sequence(int start, int limit, BidiCharacterType startOfSequence, BidiCharacterType endOfSequence,
                int embeddingLevel)
            {
                Debug.Assert(start >= 0);
                Debug.Assert(limit > start);
                Debug.Assert((startOfSequence == BidiCharacterType.L) || (startOfSequence == BidiCharacterType.R));
                Debug.Assert((endOfSequence == BidiCharacterType.L) || (endOfSequence == BidiCharacterType.R));
                Debug.Assert(embeddingLevel >= 0);

                mStart = start;
                mLimit = limit;
                mStartOfSequence = startOfSequence;
                mEndOfSequence = endOfSequence;
                mEmbeddingLevel = embeddingLevel;
            }

            internal int Start
            {
                get { return mStart; }
            }

            internal int Limit
            {
                get { return mLimit; }
            }

            internal BidiCharacterType StartOfSequence
            {
                get { return mStartOfSequence; }
            }

            internal BidiCharacterType EndOfSequence
            {
                get { return mEndOfSequence; }
            }

            internal int EmbeddingLevel
            {
                get { return mEmbeddingLevel; }
            }

            private readonly int mStart;
            private readonly int mLimit;
            private readonly BidiCharacterType mStartOfSequence;
            private readonly BidiCharacterType mEndOfSequence;
            private readonly int mEmbeddingLevel;
        }

        static BidiAlgorithm()
        {
            const int fieldCount = 6;

            int[,] fieldOffsetsAndLengths = new int[,]
            {
                {0, 16},
                {16, 1}, // 1-bit flag 'is a character of an RTL number with Hebrew separators'.
                {17, 7}, // Bidi character types. Our implementation supports 19 types and the latest spec declares 23.
                {24, 8}, // Embedding levels. We support up to 64 levels and the latest spec raises this limit to 128.
                {32, 1}, // UseHebrewSeparator
                {33, 31}
            };

            gFieldMasks = new long[fieldCount];
            gFieldShifts = new int[fieldCount];

            int freeBlockOffset = 0;
            for (int fieldIndex = 0; fieldIndex < fieldCount; fieldIndex++)
            {
                int fieldOffset = fieldOffsetsAndLengths[fieldIndex, 0];
                int fieldLength = fieldOffsetsAndLengths[fieldIndex, 1];

                Debug.Assert(fieldOffset >= 0);
                Debug.Assert(fieldLength > 0);
                Debug.Assert(fieldOffset >= freeBlockOffset);

                int shift = 64/*sizeof(long) * 8*/ - (fieldOffset + fieldLength);
                Debug.Assert(shift >= 0);
                long mask = (((long)1 << fieldLength) - 1) << shift;

                gFieldMasks[fieldIndex] = mask;
                gFieldShifts[fieldIndex] = shift;

                freeBlockOffset = fieldOffset + fieldLength;
            }
        }

        // The following fields contain information used by getter and setter methods to access individual fields
        // of character-related data.
        /// JAVA-changed from unsigned long to (signed) long for autoportability to Java.
        private static readonly long[] gFieldMasks;
        private static readonly int[] gFieldShifts;
        /// <summary>
        /// The highest level at which RLE and RLO still start an embedding.
        /// </summary>
        /// <remarks>
        /// Together with <see cref="MaxLevelBelowLtrEmbedding"/> keeps explicit levels within 61, the maximum depth
        /// of the algorithm. Both limits are one level stricter than the algorithm requires.
        /// </remarks>
        private const int MaxLevelBelowRtlEmbedding = 59;

        /// <summary>
        /// The highest level at which LRE and LRO still start an embedding.
        /// </summary>
        private const int MaxLevelBelowLtrEmbedding = 58;

        private const int CharFieldIndex = 0;
        private const int RequiresHebrewLocaleFieldIndex = 1;
        private const int BidiTypeFieldIndex = 2;
        private const int EmbeddingLevelFieldIndex = 3;
        private const int UseHebrewSeparatorsFieldIndex = 4;
        private const int SourceRunIndexFieldIndex = 5;


        /// <summary>
        /// Characters and related information used by the algorithm. Use the corresponding getter and setter methods to access
        /// individual data fields.
        /// </summary>
        /// <remarks>
        /// Items of this array are in fact packed structures containing characters and related information such as their levels
        /// and bidi types. See the static constructor of this class for information on internal representation of data.
        /// It would be better to use an array of structures instead, but structures cannot be ported to Java,
        /// and classes are too heavy to create one per character.
        /// </remarks>
        /// JAVA-changed from unsigned long to (signed) long for autoportability to Java.
        private long[] mData;

        private readonly int mParagraphEmbeddingLevel;
        private readonly bool mConvertVisualToLogicalOrder;
        private readonly bool mConvertToMsWordOrder;
        private readonly bool mNumbersTakePrecedingLevel;
        private readonly bool mKeepLogicalOrder;

        private readonly bool mIsRtlParagraph;

        /// <summary>
        /// Indicates whether the Unicode bidirectional algorithm has been applied to the text.
        /// </summary>
        private bool mAlgorithmIsApplied;
    }
}
