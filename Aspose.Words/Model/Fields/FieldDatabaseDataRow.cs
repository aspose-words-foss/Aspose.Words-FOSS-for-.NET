// Copyright (c) 2001-2026 Aspose Pty Ltd. All Rights Reserved.
// 15/06/2022 by Edward Voronov

namespace Aspose.Words.Fields
{
    /// <summary>
    /// Provides data for the <see cref="FieldDatabase"/> field result.
    /// <para>To learn more, visit the <a href="https://docs.aspose.com/words/net/working-with-fields/">Working with Fields</a> documentation article.</para>
    /// </summary>
    public class FieldDatabaseDataRow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FieldDatabaseDataRow"/> class.
        /// </summary>
        public FieldDatabaseDataRow(params string[] values)
        {
            Values = values;
        }

        /// <summary>
        /// Gets values that belong to this row.
        /// </summary>
        public string[] Values { get; }
    }
}
