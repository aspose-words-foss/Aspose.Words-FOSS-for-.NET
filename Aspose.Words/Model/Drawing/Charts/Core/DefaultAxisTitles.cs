// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 06/06/2023 by Alexander Zhiltsov

using System.Collections.Generic;

namespace Aspose.Words.Drawing.Charts.Core
{
    /// <summary>
    /// Allows to get axis default title text.
    /// </summary>
    internal static class DefaultAxisTitles
    {
        static DefaultAxisTitles()
        {
            gAxisTitles[DmlChartUtil.EnglishCulture] = "Axis Title";// English
            gAxisTitles["ru"] = "Название оси";        // Russian
            gAxisTitles["ja"] = "軸ラベル";             // Japanese
            gAxisTitles["zh"] = "坐标轴标题";           // ChineseChina
            gAxisTitles["zh-tw"] = "座標軸標題";        // ChineseTaiwan
            gAxisTitles["fr"] = "Titre de l'axe";      // French
            gAxisTitles["es"] = "Título del eje";      // Spanish
            gAxisTitles["pt"] = "Título do Eixo";      // Portuguese
            gAxisTitles["it"] = "Titolo asse";         // Italian
            gAxisTitles["de"] = "Achsentitel";         // German
            gAxisTitles["ko"] = "축 제목";              // Korean
        }

        /// <summary>
        /// Returns the default chart title text based on the current culture.
        /// </summary>
        internal static string GetTitle()
        {
            return DmlChartUtil.GetTitle(gAxisTitles);
        }

        private static readonly Dictionary<string, string> gAxisTitles =
            new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase);
    }
}
