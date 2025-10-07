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
                string newText = cell.Gettext();

                if (newText != null)
                {
                    var targetCell = this.GetCell(cell.GetrowIndex(), cell.GetcolIndex());
                    if (targetCell != null)
                    {
                        targetCell.Settext(newText);
                    }
                }
            }
            else if (e.PropertyName == "ValueChanged")
            {
                var sourceCell = this.GetCell(cell.GetcolIndex(), cell.GetrowIndex());
                if (sourceCell != null)
                {
                    string text = sourceCell.Gettext();
                    var targetCell = this.GetCell(cell.GetrowIndex(), cell.GetcolIndex());
                    if (targetCell != null)
                    {
                        targetCell.Settext(text);
                    }
                }
            }

            this.CellPropertyChanged?.Invoke(sender, e);
        }

        /// <summary>
        /// Demo function for the cell class.
        /// </summary>
        public void Demo()
        {
            var rand = new Random();

            // set the text in about 50 random cells to a text string
            for (int i = 0; i < 50; i++)
            {
                int randomRow = rand.Next(0, 50); // Adjusted to 50 rows
                int randomCol = rand.Next(0, 26); // Adjusted to 26 columns
                this.cells[randomCol, randomRow].Settext("Hello World!");
            }

            for (int i = 0; i < this.rowCount; i++)
            {
                // This is cell B#”
                this.cells[1, i].Settext("This is cell B" + (i + 1));
            }

            // set the text in every cell in column A to “=B#”
            for (int i = 0; i < this.rowCount; i++)
            {
                this.cells[0, i].Settext("=B" + (i + 1));
            }
        }
    }
}
