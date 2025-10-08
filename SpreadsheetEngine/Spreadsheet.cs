// <copyright file="Spreadsheet.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Mitchell Footer
// 11751990

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Will serve as a container for a 2D array of cells/factory for cells.
    /// </summary>
    public class Spreadsheet
    {
        private Cell[,] cells;
        private int columnCount;
        private int rowCount;

        private static Spreadsheet instance;

        /// <summary>
        /// Gets the singleton instance of the Spreadsheet.
        /// If it doesn't exist yet, it will be automatically created.
        /// </summary>
        public static Spreadsheet GetInstance()
        {
            if (instance == null)
            {
                CreateInstance();
            }

            return instance;
        }

        /// <summary>
        /// Creates a new Spreadsheet instance with default size (e.g. 50 rows × 26 columns).
        /// </summary>
        private static void CreateInstance()
        {
            instance = new Spreadsheet(50, 26);
        }

        /// <summary>
        /// Creates the singleton instance, if not already created.
        /// </summary>
        /// <param name="row">Number of rows.</param>
        /// <param name="col">Number of columns.</param>
        public static Spreadsheet CreateInstance(int row, int col)
        {
            if (instance == null)
            {
                instance = new Spreadsheet(row, col);
            }

            return instance;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Spreadsheet"/> class.
        /// </summary>
        /// <param name="row">Our row Param determining how many rows our spreadsheet application has.</param>
        /// <param name="col">>Our col Param determining how many columns our spreadsheet application has.</param>
        public Spreadsheet(int row, int col)
        {
            this.cells = new Cell[col, row];
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    this.cells[j, i] = new InstantiatedCell(i, j);

                    this.cells[j, i].PropertyChanged += this.Cell_PropertyChanged;
                }
            }

            this.rowCount = row;
            this.columnCount = col;
        }

        /// <summary>
        /// CellProperty Changed Event.
        /// </summary>
        public event PropertyChangedEventHandler CellPropertyChanged = (sender, e) => { };

        /// <summary>
        /// GetColumnCount method.
        /// </summary>
        /// <returns>Column Count value.</returns>
        public int GetColumnCount()
        {
            return this.columnCount;
        }

        /// <summary>
        /// GetRowCount method.
        /// </summary>
        /// <returns>RowCount value.</returns>
        public int GetRowCount()
        {
            return this.rowCount;
        }

        /// <summary>
        /// GetCell method.
        /// </summary>
        /// /// <param name="rowIndex">The row index for the cell.</param>
        /// <param name="columnIndex">The column index for the cell.</param>
        /// <returns>Cell at index, or null if empty.</returns>
        public Cell GetCell(int rowIndex, int columnIndex)
        {
            // Check if row and column indices are within valid range
            if (rowIndex < 0 || rowIndex >= this.rowCount || columnIndex < 0 || columnIndex >= this.columnCount)
            {
                // return null if out of range
                return null;
            }

            return this.cells[columnIndex, rowIndex];
        }

        /// <summary>
        /// Manages when a property change occurs.
        /// </summary>
        /// <param name="sender">The object that calls the Cell_PropertyChanged event.</param>
        /// <param name="e">TThe data contained in the Cell_PropertyChanged event call.</param>
        public void Cell_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
#nullable enable
            Cell? cell = sender as InstantiatedCell;

            // Check if sender is null
            if (cell == null)
            {
                return;
            }

            if (e.PropertyName == "TextChanged")
            {
                string newText = cell.GetText();

                if (newText != null)
                {
                    var targetCell = this.GetCell(cell.RowIndex, cell.ColumnIndex);
                    if (targetCell != null)
                    {
                        targetCell.SetText(newText);
                    }
                }
            }
            else if (e.PropertyName == "ValueChanged")
            {
                var sourceCell = this.GetCell(cell.RowIndex, cell.ColumnIndex);
                if (sourceCell != null)
                {
                    string text = sourceCell.GetText();
                    var targetCell = this.GetCell(cell.RowIndex, cell.ColumnIndex);
                    if (targetCell != null)
                    {
                        targetCell.SetText(text);
                    }
                }
            }

            this.CellPropertyChanged?.Invoke(sender, e);
        }
    }
}
