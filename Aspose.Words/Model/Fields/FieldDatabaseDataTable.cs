// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 15/06/2022 by Edward Voronov

using System.Collections.Generic;

namespace Aspose.Words.Fields
{
    /// <summary>
    /// Provides data for the <see cref="FieldDatabase"/> field result.
    /// <para>To learn more, visit the <a href="https://docs.aspose.com/words/net/working-with-fields/">Working with Fields</a> documentation article.</para>
    /// </summary>
    public class FieldDatabaseDataTable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldDatabaseDataTable"/> class.
        /// </summary>
        public FieldDatabaseDataTable(params string[] columnNames)
        {
            ColumnNames = columnNames;
            Rows = new List<FieldDatabaseDataRow>();
        }

        /// <summary>
        /// Gets columns that belong to this table.
        /// </summary>
        public string[] ColumnNames { get; }

        /// <summary>
        /// Gets rows that belong to this table.
        /// </summary>
        public IList<FieldDatabaseDataRow> Rows { get; }
    }
}
