// <copyright file="VariableNode.cs" company="PlaceholderCompany">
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
    /// Our variable value node class for the expression tree.
    /// </summary>
    internal class VariableNode : Node
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VariableNode"/> class.
        /// </summary>
        public VariableNode()
        {
            this.VarName = string.Empty;
        }

        /// <summary>
        /// Gets or sets our VarVal value.
        /// </summary>
        public double VarValue { get; set; }

        /// <summary>
        /// Gets or sets our VarName value.
        /// </summary>
        public string VarName { get; set; }

        /// <summary>
        /// We evaluate our node value.
        /// </summary>
        /// <returns>Returns the evaluated value of our node.</returns>
        public override double Evaluate()
        {
            return this.VarValue;
        }
    }
}
