using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace cca
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string Expression = "";
        private double LastResult = 0;

        private double EvalInfix()
        {
            if (string.IsNullOrEmpty(Expression)) return 0;

            Stack<double> numberStack = new Stack<double>();
            Stack<char> operatorStack = new Stack<char>();

            for (int i = 0; i < Expression.Length; i++)
            {
                char ch = Expression[i];

                if (char.IsWhiteSpace(ch)) continue;

                // Handle numbers and decimal points
                if (char.IsDigit(ch) || ch == '.' || (ch == '-' && (i == 0 || Expression[i - 1] == '(')))
                {
                    string number = "";

                    // Handle negative numbers
                    if (ch == '-')
                    {
                        number += '-';
                        i++;
                        if (i >= Expression.Length) break;
                        ch = Expression[i];
                    }

                    // Parse the entire number
                    while (i < Expression.Length && (char.IsDigit(Expression[i]) || Expression[i] == '.'))
                    {
                        number += Expression[i];
                        i++;
                    }
                    i--;

                    if (double.TryParse(number, out double num))
                    {
                        numberStack.Push(num);
                    }
                    continue;
                }

                // Handle operators and parentheses
                switch (ch)
                {
                    case '(':
                        operatorStack.Push(ch);
                        break;

                    case ')':
                        while (operatorStack.Count > 0 && operatorStack.Peek() != '(')
                        {
                            ApplyOperation(numberStack, operatorStack.Pop());
                        }
                        if (operatorStack.Count > 0) operatorStack.Pop(); // Remove '('
                        break;

                    case '+':
                    case '-':
                    case '*':
                    case '/':
                        while (operatorStack.Count > 0 && GetPrecedence(operatorStack.Peek()) >= GetPrecedence(ch))
                        {
                            ApplyOperation(numberStack, operatorStack.Pop());
                        }
                        operatorStack.Push(ch);
                        break;
                }
            }

            // Apply remaining operations
            while (operatorStack.Count > 0)
            {
                ApplyOperation(numberStack, operatorStack.Pop());
            }

            return numberStack.Count > 0 ? numberStack.Pop() : 0;
        }

        private int GetPrecedence(char op)
        {
            switch (op)
            {
                case '+': case '-': return 1;
                case '*': case '/': return 2;
                default: return 0;
            }
        }

        private void ApplyOperation(Stack<double> numberStack, char op)
        {
            if (numberStack.Count < 2) return;

            double num2 = numberStack.Pop();
            double num1 = numberStack.Pop();

            try
            {
                double result = Calculate(num1, num2, op);
                numberStack.Push(result);
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Error: Division by zero!", "Calculation Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                numberStack.Push(0);
            }
        }

        private double Calculate(double num1, double num2, char op)
        {
            switch (op)
            {
                case '*': return num1 * num2;
                case '/':
                    if (num2 == 0) throw new DivideByZeroException();
                    return num1 / num2;
                case '+': return num1 + num2;
                case '-': return num1 - num2;
                default: return 0;
            }
        }

        private void AddToExpression(Button bt)
        {
            if (Expression.Length > 0)
            {
                char lastChar = Expression[Expression.Length - 1];
                char newChar = bt.Text[0];

                // Prevent multiple operators in sequence (except for negative numbers)
                if (IsOperator(lastChar) && IsOperator(newChar) && newChar != '-')
                {
                    Expression = Expression.Remove(Expression.Length - 1, 1);
                }
            }

            Expression += bt.Text;
            Lbcurrent.Text = Expression;
        }

        private bool IsOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/';
        }

        private void EnterNumberOrSign(object sender, EventArgs e)
        {
            AddToExpression((Button)sender);
        }

        private void Equal_Click(object sender, EventArgs e)
        {
            try
            {
                LastResult = EvalInfix();
                Lbanswer.Text = LastResult.ToString();
                Lbcurrent.Text = Expression + " =";
                Expression = LastResult.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error evaluating expression: {ex.Message}",
                              "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AC_Click(object sender, EventArgs e)
        {
            Lbanswer.Text = "0";
            Lbcurrent.Text = "";
            Expression = "";
            LastResult = 0;
        }

        private void Percentage_Click(object sender, EventArgs e)
        {
            try
            {
                double currentValue = string.IsNullOrEmpty(Expression) ? LastResult : EvalInfix();
                double percentage = currentValue / 100.0;

                Lbcurrent.Text = currentValue.ToString() + "%";
                Lbanswer.Text = percentage.ToString();
                Expression = percentage.ToString();
                LastResult = percentage;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating percentage: {ex.Message}",
                              "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Square_Click(object sender, EventArgs e)
        {
            try
            {
                double currentValue = string.IsNullOrEmpty(Expression) ? LastResult : EvalInfix();
                double squared = currentValue * currentValue;

                Lbcurrent.Text = $"sqr({currentValue})";
                Lbanswer.Text = squared.ToString();
                Expression = squared.ToString();
                LastResult = squared;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating square: {ex.Message}",
                              "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MakeTheResultNegative_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Expression))
            {
                try
                {
                    double currentValue = EvalInfix();
                    LastResult = -currentValue;
                    Expression = LastResult.ToString();
                }
                catch
                {
                    LastResult = -LastResult;
                    Expression = LastResult.ToString();
                }
            }
            else
            {
                LastResult = -LastResult;
                Expression = LastResult.ToString();
            }

            Lbanswer.Text = LastResult.ToString();
            Lbcurrent.Text = Expression;
        }
    }
}

/*using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace cca
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        static string Expression = "";
        double Number1;
        double Number2; 
        static float LastResult = 0; 
        char sign = '\0';
        bool bcheckdot = false;
        bool Isconsequences;


        static float EvalInfix()
        {
            Stack<float> sF = new Stack<float>(); // Stack for numbers
            Stack<char> sC = new Stack<char>();   // Stack for operators

            for (int i = 0; i < Expression.Length; i++)
            {
                    string number = "";
                char ch = Expression[i];
                if (char.IsDigit(ch) || ch == '.' || (ch == '-' && (i == 0 || Expression[i - 1] == '(')))
                {

                    // Handle negative sign if present
                    if (ch == '-')
                    {
                        number += '-';
                        i++;
                        if (i >= Expression.Length) break; // prevent out-of-range
                        ch = Expression[i];
                    }
                    while (i < Expression.Length && (char.IsDigit(Expression[i]) || Expression[i] == '.'))
                    {
                        number += Expression[i];
                        i++;
                    }i--;
                    sF.Push(float.Parse(number));
                    continue;
                }

                else
                {
                    switch (ch)
                    {
                        case '(':
                            sC.Push(ch);
                            break;

                        case '*':
                        case '/':
                            while (sC.Count > 0 && (sC.Peek() == '*' || sC.Peek() == '/'))
                            {
                                ApplyOperation(sF, sC.Pop());
                            }
                            sC.Push(ch);
                            break;

                        case '+':
                        case '-':
                            while (sC.Count > 0 && sC.Peek() != '(')
                            {
                                ApplyOperation(sF, sC.Pop());
                            }
                            sC.Push(ch);
                            break;

                        case ')':
                            while (sC.Count > 0 && sC.Peek() != '(')
                            {
                                ApplyOperation(sF, sC.Pop());
                            }
                            if (sC.Count > 0) sC.Pop(); // Remove '('
                            break;
                    }
                }
            }

            // Apply remaining operations
            while (sC.Count > 0)
            {
                ApplyOperation(sF, sC.Pop());
            }

            return sF.Peek(); // Final result
        }

        static void ApplyOperation(Stack<float> sF, char op)
        {
            float op1 = sF.Pop();
            float op2 = sF.Pop();
            sF.Push(Calculate(op2, op1, op));
        }

        static float Calculate(float num1, float num2, char op)
        {
            switch (op)
            {
                case '*': return num1 * num2;
                case '/': return num1 / num2;
                case '+': return num1 + num2;
                case '-': return num1 - num2;
                default: return 0;
            }
        }

        void AddToExpression(Button bt)
        {
            bool f;
            bool s;
            if (Expression.Count() > 1)
            {
                f = char.IsDigit(Expression[Expression.Length - 1]);
                s = char.IsDigit(bt.Text[0]);
                if (!s && !f)
                Expression = Expression.Remove(Expression.Length - 1, 1);
                    
                        
            }

            Expression += bt.Text.ToString();
            Lbcurrent.Text = Expression;
        }


        private void EnterNumberOrSign(object sender, EventArgs e)
        {
            AddToExpression((Button)sender);
        }

        private void Equal_Click(object sender, EventArgs e)
        {
            LastResult = EvalInfix();
            Lbanswer.Text = LastResult.ToString();
            Lbcurrent.Text = Expression;
            Expression = LastResult.ToString();
        }

        private void AC_Click(object sender, EventArgs e)
        {
            Lbanswer.Text = "0";
            Lbcurrent.Text = "";
            Expression = "";
            LastResult = 0;
        }

        private void Percentage_Click(object sender, EventArgs e)
        {
            Equal_Click(this,e);
            Lbcurrent.Text = LastResult.ToString() + "%";
            if (LastResult == 0)
            { return; }
            LastResult = LastResult / 100;
            //LastResult = Result;
            //Number2 = Result;

            Lbanswer.Text = LastResult.ToString();
            Expression = LastResult.ToString();
        }

        private void Square_Click(object sender, EventArgs e)
        {
            Equal_Click(this,e);
            if (LastResult == 0)
            { LastResult = LastResult;return; }
            Lbcurrent.Text = "sqr(" + LastResult + ")";
            LastResult *= LastResult;
            Expression = LastResult.ToString();
            Lbanswer.Text = LastResult.ToString();
        }

        private void MakeTheResultNegative_Click(object sender, EventArgs e)
        {
            LastResult = -LastResult;
            Lbanswer.Text = LastResult.ToString();
     
        }
    } 
}*/