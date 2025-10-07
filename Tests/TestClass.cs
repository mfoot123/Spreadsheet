// NUnit 3 tests
// See documentation : https://github.com/nunit/docs/wiki/NUnit-Documentation

namespace HW4.Tests
{
    using System.Globalization;
    using NUnit.Framework;
    using SpreadsheetEngine;

    [TestFixture]
    public class TestClass
    {
        SpreadsheetEngine.Spreadsheet sheet = new SpreadsheetEngine.Spreadsheet(26, 50);
        [Test]
        public void TestCellA1()
        {
            // Input String to A1 cell
            sheet.GetCell(0, 0).Settext("Hello World!");

            // Compare Value
            Assert.That(sheet.GetCell(0, 0).Gettext(), Is.EqualTo("Hello World!"));
        }


        [Test]
        public void TestCellRand()
        {
            // select a random cell
            var rand = new Random();
            int col = rand.Next(0, 26);
            int row = rand.Next(0, 50);
            // set the text of the randomly selected cell
            sheet.GetCell(col, row).Settext("Randomly Selected!");
            // compare
            Assert.That(sheet.GetCell(col, row).Gettext(), Is.EqualTo("Randomly Selected!"));
        }

        [Test]
        public void TestCellBlank()
        {
            // Input String to A1 cell
            sheet.GetCell(0, 0).Settext("Hello World!");
            sheet.GetCell(0, 0).Settext(" ");

            // Compare Value
            Assert.That(sheet.GetCell(0, 0).Gettext(), Is.EqualTo(" "));
        }

        [Test]
        [TestCase("3+5", ExpectedResult = 8.0)] // expression with a single operator
        [TestCase("100/10*10", ExpectedResult = 100.0)] // mixing operators (/ and *) with same precedence
        [TestCase("100/(10*10)", ExpectedResult = 1.0)] // mixing operators (/ and *) with same precedence and parenthesis
        [TestCase("7-4+2", ExpectedResult = 5.0)] // mixing operators (+ and -) with same precedence
        [TestCase("10/(7-2)", ExpectedResult = 2.0)] // operators with different precedence with parentheses - higher precedence first
        [TestCase("(12-2)/2", ExpectedResult = 5.0)] // operators with different precedence with parentheses - lower precedence first
        [TestCase("(((((2+3)-(4+5)))))", ExpectedResult = -4.0)] // extra parentheses and negative result
        [TestCase("2*3+5", ExpectedResult = 11.0)] // operators with different precedence - higher precedence first
        [TestCase("2+3*5", ExpectedResult = 17.0)] // operators with different precedence - lower precedence first
        [TestCase("2 + 3 * 5", ExpectedResult = 17.0)] // spaces and mixing operators (+ and *) with different precedence
        [TestCase("5/0", ExpectedResult = double.PositiveInfinity)] // Dividing a floating-point value by zero doesn't throw an exception;

        // it results in positive infinity, negative infinity, or not a number (NaN),
        // according to the rules of IEEE 754 arithmetic.
        /// <summary>
        /// Tests all of our normal cases.
        /// </summary>
        /// <param name="expression">Our expression we need to evaluate.</param>
        /// had to disable because it wasnt recognizing my summary description.
#pragma warning disable SA1600 // Elements should be documented
        public double TestEvaluateNormalCases(string expression)
#pragma warning restore SA1600 // Elements should be documented
        {
            ExpressionTree exp = new ExpressionTree(expression);
            return exp.Evaluate();
        }

        /// <summary>
        /// Tests for Invalid Operation if expression is empty.
        /// </summary>
        [Test]
        public void TestEmptyExpression()
        {
            ExpressionTree exp = new ExpressionTree(string.Empty);
            Assert.That(() => exp.Evaluate(), Throws.TypeOf<System.InvalidOperationException>());
        }

        /// <summary>
        /// Tests for Application Exception if there is an invalid exception.
        /// </summary>
        /// <param name="expression">Our expression we need to evaluate.</param>
        [TestCase("((2+5))-2(2+3))")]
        public void TestConstructInvalidExpression(string expression)
        {
            Assert.That(() => new ExpressionTree(expression), Throws.TypeOf<System.ApplicationException>());
        }

        /// <summary>
        /// Tests for Application Exception if there is an unsupported operator.
        /// </summary>
        /// <param name="expression">Our expression we need to evaluate.</param>
        [TestCase("4%2")]
        public void TestEvaluateUnsupportedOperator(string expression)
        {
            ExpressionTree exp = new ExpressionTree(expression);
            Assert.That(() => exp.Evaluate(), Throws.TypeOf<System.ApplicationException>());
        }

        /// <summary>
        /// Tests for infinity cases.
        /// </summary>
        [Test]
        public void TestInfinity()
        {
            string maxValue = double.MaxValue.ToString("F", CultureInfo.InvariantCulture);
            double result = new ExpressionTree($"{maxValue}+{maxValue}").Evaluate();
            Assert.True(double.IsInfinity(result));
        }

        /// <summary>
        /// Tests expressions with variable values cases.
        /// </summary>
        [Test]
        public void TestExpressionsWithVariableValues()
        {
            ExpressionTree exp = new ExpressionTree("A3+5");
            exp.SetVariable("A3", 23);
            Assert.AreEqual(28, exp.Evaluate());

            exp = new ExpressionTree("B2+A3*5");
            exp.SetVariable("A3", 3);
            exp.SetVariable("B2", 2);
            Assert.AreEqual(17, exp.Evaluate());
        }
    }
}
