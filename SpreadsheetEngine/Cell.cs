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
        /// <summary>
        /// value string that equates to formulas.
        /// </summary>
        // style cop wanted me to change this to Value from value as well as make it private
#pragma warning disable SA1401 // Fields should be private
        protected internal string Value = string.Empty;
#pragma warning restore SA1401 // Fields should be private

        /// <summary>
        /// represents the actual text that’s typed into the cell.
        /// </summary>
        // the feild is private so I have suppressed it
#pragma warning disable SA1401 // Fields should be private
        private protected string text = string.Empty;
#pragma warning restore SA1401 // Fields should be private

        private readonly int rowIndex;
        private readonly int columnIndex;

        /// <summary>
        /// Initializes a new instance of the <see cref="Cell"/> class.
        /// </summary>
        /// <param name="rowIndex"> Index for the row our cell is currently.</param>
        /// <param name="columnIndex"> Index for the column our cell is currently.</param>
        public Cell(int rowIndex, int columnIndex)
        {
            this.columnIndex = columnIndex;
            this.rowIndex = rowIndex;
        }

        /// <inheritdoc/>
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };

        /// <summary>
        /// GetcolIndex method.
        /// </summary>
        /// <returns>Column Index.</returns>
        public int GetcolIndex()
        {
            return this.columnIndex;
        }

        /// <summary>
        /// GetrowIndex method.
        /// </summary>
        /// <returns>Row Index.</returns>
        public int GetrowIndex()
        {
            return this.rowIndex;
        }

        /// <summary>
        /// GetText method.
        /// </summary>
        /// <returns>String text.</returns>
        public string Gettext()
        {
            if(string.IsNullOrEmpty(this.text))
            {
                return string.Empty;
            }
            else
            {
                return this.text;
            }
        }

        /// <summary>
        /// GetValue method.
        /// </summary>
        /// <returns>String value.</returns>
        public string Getvalue()
        {
            return this.Value;
        }

        /// <summary>
        /// Our Settext method.
        /// </summary>
        /// <param name="text">Accepts String text.</param>
        public void Settext(string text)
        {
            // If the text is being set to the exact same text then just ignore it
            if (this.text == text)
            {
                return;
            }

            // represents the “evaluated” value of the cell
            else if (text.Substring(0, 1) == "=")
            {
                this.Value = text;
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

            this.text = text;
        }
    }
}
