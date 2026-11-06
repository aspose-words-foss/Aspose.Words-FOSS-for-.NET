// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 24/08/2018 by Victor Moskvitin

using System.Collections.Generic;

namespace Aspose.Words.Drawing.Charts.Core
{
    internal static class DefaultChartTitles
    {
        static DefaultChartTitles()
        {
            gChartTitles[DmlChartUtil.EnglishCulture] = "Chart Title";// English
            gChartTitles["ru"] = "Название диаграммы";      // Russian
            gChartTitles["ja"] = "グラフ タイトル";          // Japanese
            gChartTitles["zh"] = "图表标题";                // ChineseChina
            gChartTitles["zh-tw"] = "圖表標題";             // ChineseTaiwan
            gChartTitles["fr"] = "Titre du graphique";     // French
            gChartTitles["es"] = "Título del gráfico";     // Spanish
            gChartTitles["pt"] = "Título do gráfico";      // Portuguese
            gChartTitles["it"] = "Titolo del grafico";     // Italian
            gChartTitles["de"] = "Diagrammtitel";          // German
            gChartTitles["ko"] = "차트 제목";               // Korean
        }

        /// <summary>
        /// Returns the default chart title text based on the current culture.
        /// </summary>
        internal static string GetTitle()
        {
            return DmlChartUtil.GetTitle(gChartTitles);
        }

        private static readonly Dictionary<string, string> gChartTitles =
            new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase);
    }
}
