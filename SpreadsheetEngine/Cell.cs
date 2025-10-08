// <copyright file="Cell.cs" company="Mitchell Footer">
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
    /// Class that represents one cell in theworksheet.
    /// </summary>
    public abstract class Cell : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };

        public string Value { get; set; } = string.Empty;

        /// <summary>
        /// represents the actual text that’s typed into the cell.
        /// </summary>
        // the feild is private so I have suppressed it
#pragma warning disable SA1401 // Fields should be private
        private protected string Text = "";
#pragma warning restore SA1401 // Fields should be private

        public int RowIndex { get; }
        public int ColumnIndex { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Cell"/> class.
        /// </summary>
        /// <param name="rowIndex"> Index for the row our cell is currently.</param>
        /// <param name="columnIndex"> Index for the column our cell is currently.</param>
        public Cell(int rowIndex, int columnIndex)
        {
            this.RowIndex = rowIndex;
            this.ColumnIndex = columnIndex;
        }

        /// <summary>
        /// GetText method.
        /// </summary>
        /// <returns>String text.</returns>
        public string GetText()
        {
            if (string.IsNullOrEmpty(this.Text))
            {
                return string.Empty;
            }
            else
            {
                return this.Text;
            }
        }

        /// <summary>
        /// Our Settext method.
        /// </summary>
        /// <param name="text">Accepts String text.</param>
        public void SetText(string text)
        {
            // If the text is being set to the exact same text then just ignore it
            if (this.Text == text)
            {
                return;
            }

            // represents the “evaluated” value of the cell
            else if (text.Substring(0, 1) == "=")
            {
                EvaluateFormula(text);
                this.PropertyChanged(this, new PropertyChangedEventArgs("ValueChanged"));
            }

            // If the text is actually being changed
            else
            {
                // update the protected field
                this.Value = text;

                // fire the PropertyChanged event
                this.PropertyChanged(this, new PropertyChangedEventArgs("TextChanged"));
            }

            this.Text = text;
        }

        /// <summary>
        /// The passed in cell object's Text field begins with an '=', indicating it is
        /// a formula. This function evaluats that formula.
        /// </summary>
        /// <param name="cell"></param>
        private void EvaluateFormula(string text)
        {
            try
            {
                ExpressionTree expTree = new ExpressionTree(text.Substring(1));
                this.Value = expTree.Evaluate().ToString();
            }
            catch
            {
                throw;       // propagate error up
            }
        }
    }
}
