// <copyright file="ExpressionTree.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
// Mitchell Footer
// 11751990

namespace SpreadsheetEngine
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    /// <summary>
    /// Our expression tree class.
    /// </summary>
    public class ExpressionTree
    {
        private string expression;
        private Node root;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpressionTree"/> class.
        /// </summary>
        /// <param name="expression">Our expression we need to evaluate.</param>
        public ExpressionTree(string expression)
        {
            // Check if the expression is null or empty
            if (string.IsNullOrWhiteSpace(expression))
            {
                // If expression is empty, simply return without performing any further actions
                return;
            }

            this.SetExpression(expression);
        }

        /// <summary>
        /// Gets our expression value.
        /// </summary>
        /// <returns>Returns the string value that represents our expression.</returns>
        public string GetExpression()
        {
            return this.expression;
        }

        /// <summary>
        /// Sets our expression value.
        /// </summary>
        /// <param name="expression">Our expression we need to evaluate.</param>
        public void SetExpression(string expression)
        {
            this.expression = expression;
            this.root = this.ParseExpression(expression);
        }

        /// <summary>
        /// Evaluates our expression.
        /// </summary>
        /// <returns>Returns the evaluated expression.</returns>
        public double Evaluate()
        {
            if (this.root != null)
            {
                return this.root.Evaluate();
            }
            else
            {
                throw new InvalidOperationException("Expression is not set.");
            }
        }

        /// <summary>
        /// Sets our variable value, calls our recursive private function.
        /// </summary>
        /// <param name="variableName">The name of our variable.</param>
        /// <param name="variableValue">The value of our variable.</param>
        public void SetVariable(string variableName, double variableValue)
        {
            if (this.root != null)
            {
                this.SetVariableRecursive(this.root, variableName, variableValue);
            }
        }

        /// <summary>
        /// Recursivley sets our variable value, calls our recursive private function.
        /// </summary>
        /// <param name="node">The node our variable is associated with.</param>
        /// <param name="variableName">The name of our variable.</param>
        /// <param name="variableValue">The value of our variable.</param>
        private void SetVariableRecursive(Node node, string variableName, double variableValue)
        {
            // check the type of node
            // if variable node
            if (node is VariableNode varNode)
            {
                if (varNode.VarName == variableName)
                {
                    varNode.VarValue = variableValue;
                }
            }

            // if operator
            else if (node is OperatorNode opNode)
            {
                this.SetVariableRecursive(opNode.Left, variableName, variableValue);
                this.SetVariableRecursive(opNode.Right, variableName, variableValue);
            }
        }

        /// <summary>
        /// Parses our expression value.
        /// </summary>
        /// <param name="expression">Our expression we need to evaluate.</param>
        /// <returns>Returns an OperatorNode.</returns>
        private Node ParseExpression(string expression)
        {
            // remove spaces from expression
            expression = expression.Replace(" ", string.Empty);

            // create stacks of nodes and operators
            Stack<Node> operands = new Stack<Node>();
            Stack<char> operators = new Stack<char>();

            // iterate through each char in the expression
            for (int i = 0; i < expression.Length; i++)
            {
                // set char equal to current index
                char c = expression[i];

                // check if the char is a number
                if (char.IsDigit(c))
                {
                    // get the whole number and place it in a string
                    string number = c.ToString();
                    while (i + 1 < expression.Length && (char.IsDigit(expression[i + 1]) || expression[i + 1] == '.'))
                    {
                        number += expression[i + 1];
                        i++;
                    }

                    // check if its infinity, then push a contant node to the stack
                    double parsedNumber;
                    if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedNumber))
                    {
                        double infinity = expression[i - 1] == '-' ? double.NegativeInfinity : double.PositiveInfinity;
                        operands.Push(new ConstantNode { Value = infinity });
                    }
                    else
                    {
                        operands.Push(new ConstantNode { Value = parsedNumber });
                    }
                }

                else if (char.IsLetter(c))
                {
                    // Get the entire variable (e.g., "A1", "B23")
                    string variableName = c.ToString();
                    while (i + 1 < expression.Length && (char.IsLetter(expression[i + 1]) || char.IsDigit(expression[i + 1])))
                    {
                        variableName += expression[i + 1];
                        i++;
                    }

                    int column = char.ToUpper(variableName[0]) - 'A';
                    int row = 0;

                    // Extract numeric part after the letter(s)
                    string numberPart = new string(variableName.SkipWhile(char.IsLetter).ToArray());
                    if (int.TryParse(numberPart, out int parsedRow))
                    {
                        // spreadsheet is 0 indexed
                        row = parsedRow - 1;
                    }

                    Cell cell = Spreadsheet.GetInstance().GetCell(row, column);

                    double value = 0;
                    if (cell != null)
                    {
                        double.TryParse(cell.Value, out value);
                    }

                    operands.Push(new VariableNode
                    {
                        VarName = variableName,
                        VarValue = value,
                    });
                }

                // if char is an opening parenthesis
                else if (c == '(')
                {
                    // find the closing parenthesis
                    int closingIndex = this.FindClosingParenthesis(expression, i);

                    // extract the expression
                    string subExpression = expression.Substring(i + 1, closingIndex - i - 1);

                    // push expression to operands stack
                    operands.Push(this.ParseExpression(subExpression));

                    // keep the closing index
                    i = closingIndex;
                }

                // if the char is one of our accepted operators
                else if (c == '+' || c == '-' || c == '*' || c == '/' || c == '%')
                {
                    // compare operator precedence
                    // if the precedence of the current operator is lower than or equal to the precedence of the top operator
                    // continues until the current operator has higher precedence than the top operator on stack
                    while (operators.Count > 0 && this.Precedence(operators.Peek()) >= this.Precedence(c))
                    {
                        // pop the top operator
                        this.ProcessOperator(operands, operators.Pop());
                    }

                   // push current operator onto stack
                    operators.Push(c);
                }
                else
                {
                    // throw exception if its an invalid char
                    throw new ApplicationException($"Invalid character '{c}' in expression.");
                }
            }

            // keep going until the operator stack is empty
            while (operators.Count > 0)
            {
                this.ProcessOperator(operands, operators.Pop());
            }

            if (operands.Count != 1)
            {
                throw new ApplicationException("Invalid expression");
            }

            // return the root
            return operands.Peek();
        }

        /// <summary>
        /// Processes ouroperator.
        /// </summary>
        /// <param name="operands">Our stack of operands.</param>
        /// <param name="op">Our operator.</param>
        private void ProcessOperator(Stack<Node> operands, char op)
        {
            // Pop two operands from the stack
            Node right = operands.Pop();
            Node left = operands.Pop();

            // Create an OperatorNode with the operator and operands
            OperatorNode operatorNode = new OperatorNode(op);
            operatorNode.Left = left;
            operatorNode.Right = right;

            // Push the new OperatorNode back onto the stack
            operands.Push(operatorNode);
        }

        /// <summary>
        /// Our operator precedence.
        /// </summary>
        /// <param name="op">Our operator.</param>
        private int Precedence(char op)
        {
            if (op == '+' || op == '-')
            {
                return 1;
            }

            if (op == '*' || op == '/')
            {
                return 2;
            }

            return 0;
        }

        /// <summary>
        /// Finds the closing parentheses.
        /// </summary>
        /// <param name="expression">Our expression we need to evaluate.</param>
        /// <param name="openIndex">Our opening parenthese index.</param>
        /// <returns>Returns the index at which parentheses close.</returns>
        private int FindClosingParenthesis(string expression, int openIndex)
        {
            // set close index equal to our opening parenthese index
            int closeIndex = openIndex;

            // create a counter var to keep track of iterations
            int counter = 0;

            // while i < expression.Length
            for (int i = openIndex; i < expression.Length; i++)
            {
                // if we hit an open parenthese
                if (expression[i] == '(')
                {
                    // increment
                    counter++;
                }

                // if we hit an closed parenthese
                else if (expression[i] == ')')
                {
                    // decrement
                    counter--;
                }

                // make sure we have counted an equal number of open and close parenthese
                if (counter == 0)
                {
                    // set the index of the last seen closed parenthese
                    closeIndex = i;
                    break;
                }
            }

            // return our index
            return closeIndex;
        }
    }
}
