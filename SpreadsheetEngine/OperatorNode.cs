// <copyright file="OperatorNode.cs" company="PlaceholderCompany">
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
    /// Our operator value node class for the expression tree.
    /// </summary>
    public class OperatorNode : Node
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OperatorNode"/> class.
        /// </summary>
        /// <param name="op">Our operator to use in our evaluation.</param>
        public OperatorNode(char op)
        {
            this.Operator = op;
            this.Left = null;
            this.Right = null;
        }

        /// <summary>
        /// Gets or sets our operator value.
        /// </summary>
        public char Operator { get; set; }

        /// <summary>
        /// Gets or sets our Left value.
        /// </summary>
        public Node Left { get; set; }

        /// <summary>
        /// Gets or sets our Right value.
        /// </summary>
        public Node Right { get; set; }

        /// <summary>
        /// We evaluate our left and right nodes accordingly.
        /// </summary>
        /// <returns>Returns the evaluated value of our left and right nodes.</returns>
        public override double Evaluate()
        {
            switch (this.Operator)
            {
                case '+':
                    return this.Left.Evaluate() + this.Right.Evaluate();
                case '-':
                    return this.Left.Evaluate() - this.Right.Evaluate();
                case '*':
                    return this.Left.Evaluate() * this.Right.Evaluate();
                case '/':
                    return this.Left.Evaluate() / this.Right.Evaluate();
                default:
                    throw new System.ApplicationException($"Unsupported operator: {this.Operator}");
            }
        }
    }
}
