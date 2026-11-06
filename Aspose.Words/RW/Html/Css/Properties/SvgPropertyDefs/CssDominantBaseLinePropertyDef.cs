// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 29/04/2020 by Nikolay Sezganov

namespace Aspose.Words.RW.Html.Css
{
    /// <summary>
    /// Implements 'dominant-baseline' CSS property for SVG.
    /// </summary>
    internal class CssDominantBaseLinePropertyDef : CssIndividualSimplePropertyDef
    {
        internal CssDominantBaseLinePropertyDef()
            : base(
                "dominant-baseline",
                true,
                CssValue.Auto,
                // auto | baseline | text-bottom | alphabetic | ideographic | middle | central | center |
                // mathematical | hanging | text-top | top | bottom |
                // text-before-edge | text-after-edge | before-edge | after-edge
                CssValueFilter.Values(
                    CssValue.Auto,
                    CssValue.Baseline,
                    CssValue.TextBottom,
                    CssValue.Alphabetic,
                    CssValue.Ideographic,
                    CssValue.Middle,
                    CssValue.Central,
                    CssValue.Center,
                    CssValue.Mathematical,
                    CssValue.Hanging,
                    CssValue.TextTop,
                    CssValue.Top,
                    CssValue.Bottom,
                    CssValue.TextBeforeEdge,
                    CssValue.TextAfterEdge,
                    CssValue.BeforeEdge,
                    CssValue.AfterEdge))
        {
            // Empty constructor.
        }
    }
}
