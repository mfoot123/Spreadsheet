// <copyright file="ConstantNode.cs" company="PlaceholderCompany">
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
    /// Our constant value node class for the expression tree.
    /// </summary>
    public class ConstantNode : Node
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConstantNode"/> class.
        /// </summary>
        public ConstantNode()
        {
        }

        /// <summary>
        /// Gets or sets our double value for a constant.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// Evaluates our node value.
        /// </summary>
        /// <returns>Returns the evaluated value of our node.</returns>
        public override double Evaluate()
        {
            return this.Value;
        }
    }
}
