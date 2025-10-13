using System;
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
        //static double Result    = 0;
        static float LastResult = 0;
        //double ResultbeforDot = 0;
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
            //Expression = LastResult;
        //    LastResult = -LastResult;
        //    Lbcurrent.Text = LastResult.ToString();
        //    if ()
        //        Lbanswer.Text = ""LastResult.ToString();
        //    Number1 = -Number1;
        //    Number2 = -Number2;
        //    LastResult = -LastResult;
        }
    } 
}