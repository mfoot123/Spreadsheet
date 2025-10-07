// <copyright file="InstantiatedCell.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Mitchell Footer
// 11751990

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Instantiates a cell since our Cell.cs class is abtract and cannot be instantiated.
    /// </summary>
    public class InstantiatedCell : Cell
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InstantiatedCell"/> class.
        /// </summary>
        /// <param name="rowIndex">Index of the row.</param>
        /// <param name="columnIndex">Index of the column.</param>
        public InstantiatedCell(int rowIndex, int columnIndex)
            : base(rowIndex, columnIndex)
        {
        }
    }
}
