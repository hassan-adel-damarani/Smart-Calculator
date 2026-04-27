using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calc_8
{

    public class InfxToPosx
    {
        enum Type { number, character };

        public static int prec(char c)
        {
            if (c == '^')
                return 3;
            else if (c == '/' || c == '*')
                return 2;
            else if (c == '+' || c == '-')
                return 1;
            else
                return -1;
        }

        public static string InfixToPostfix(string s)
        {
            Stack<char> st = new Stack<char>();
            string result = "";

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c >= '0' && c <= '9') 
                    result += c;

                else if (c == '(')
                    st.Push(c);

                else if (c == ')')
                {
                    while (st.Peek() != '(')
                    {
                        result += st.Pop();
                    }
                    st.Pop();
                }

                else
                {
                    while ((st.Count != 0) && (prec(c) <= prec(st.Peek())) && c != '^') 
                   
                    { result += st.Pop(); }
                    st.Push(c);

                }

            }
            while (st.Count != 0)
            {
                result += st.Pop();
            }
            return result;
        }
        public static bool ValidateExpression (string S)
        {
            Type next = Type.number;
            for (int i = 0; i < S.Length; i++)
            {
                if (S[i] >= '0'&& S[i] <= '9' && next == Type.number)
                {
                    next = Type.character;
                }
                else if ((S[i] == '+' || S[i] == '-' || S[i] == '*' || S[i] == '/' || S[i] == '^' )&&
                    i != (S.Length -1 ) && next == Type.character)
                { next = Type.number; }
                else
                {  return false; }

            }

           return true;

        }
        public static double EvaluatePostfix(String S)
        {
            Stack<double> stack = new Stack<double>();
            foreach (char token in S)
            {
                if (token >= '0' && token <= '9')
                { stack.Push((double)token - '0'); }

                else
                {
                    double val1 = stack.Pop();
                    double val2 = stack.Pop();
                    switch (token)
                    {
                        case '+':
                            stack.Push(val2 + val1);
                            break;
                        case '-':
                            stack.Push(val2 - val1);
                            break;
                        case '*':
                            stack.Push(val2 * val1);
                            break;
                        case '/':
                            stack.Push(val2 / val1);
                            break;
                        case '^':
                            stack.Push((double)Math.Pow(val2, val1));
                            break;

                    }
                }
            }
            return stack.Pop();
        }

    }


    public partial class Form1 : Form
    {
        private TextBox textBox1;
        private Button button0;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;


        private Button buttonDot;
        private Button buttonMulti;
        private Button buttonDiv;
        private Button buttonM;
        private Button buttonP;
        private Button buttonEq;
        private Button buttonC;
        private Button buttonExp;
        string input = null;
        double result = 0.0;

        
        public Form1()
        {
            InitializeComponent();
            Calc();
        }
        private void txtBx_Changed(object sender , EventArgs e)
        {
            input=this.textBox1.Text;
            if (input.Length != 0)
            {
                if (input[input.Length - 1] == '=' && input.Length > 1)
                {
                    input = input.Substring(0, input.Length - 1);
                    
                    bool CheckExp = InfxToPosx.ValidateExpression(input);
                    if (CheckExp)
                    {
                        string postfix = InfxToPosx.InfixToPostfix(input);

                        result = InfxToPosx.EvaluatePostfix(postfix);

                        this.textBox1.Text = input + "=" + Math.Round(result, 2);
                    }
                    else
                    {
                        this.textBox1.Text = "Invalid expression. Please try again.";
                    }

                }

            }
        }

        private void btn0_Click (object sender , EventArgs e)
        {
            input += "0";
            this.textBox1.Text = input;
        }
        private void btn1_Click(object sender, EventArgs e)
        {
            input += "1";
            this.textBox1.Text = input;
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            input += "2";
            this.textBox1.Text = input;
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            input += "3";
            this.textBox1.Text = input;
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            input += "4";
            this.textBox1.Text = input;
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            input += "5";
            this.textBox1.Text = input;
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            input += "6";
            this.textBox1.Text = input;
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            input += "7";
            this.textBox1.Text = input;
        }
        private void btn8_Click(object sender, EventArgs e)
        {
            input += "8";
            this.textBox1.Text = input;
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            input += "9";
            this.textBox1.Text = input;
        }
        private void btnMulti_Click(object sender, EventArgs e)
        {
            input += "*";
            this.textBox1.Text = input;
        }
        private void btnDiv_Click(object sender, EventArgs e)
        {
            input += "/";
            this.textBox1.Text = input;
        }
        private void btnM_Click(object sender, EventArgs e)
        {
            input += "-";
            this.textBox1.Text = input;
        }
        private void btnP_Click(object sender, EventArgs e)
        {
            input += "+";
            this.textBox1.Text = input;
        }
        private void btnExp_Click(object sender, EventArgs e)
        {
            input += "^";
            this.textBox1.Text = input;
        }
        private void btnEq_Click(object sender, EventArgs e)
        {
            input += "=";
            this.textBox1.Text = input;
        }
        private void btnDot_Click(object sender, EventArgs e)
        {
            
        }
        private void btnC_Click(object sender, EventArgs e)
        {
     
            this.textBox1.Text = null;
            this.input = null;
        }
        private void Calc ()
        {
           
            this.textBox1 = new TextBox();
            this.button0 = new Button();
            this.button1 = new Button();
            this.button2 = new Button();
            this.button3 = new Button();
            this.button4 = new Button();
            this.button5 = new Button();
            this.button6 = new Button();
            this.button7 = new Button();
            this.button8 = new Button();
            this.button9 = new Button();


            this.buttonDot   = new Button();
            this.buttonMulti = new Button();
            this.buttonDiv   = new Button();
            this.buttonM     = new Button();
            this.buttonP     = new Button();
            this.buttonEq    = new Button();
            this.buttonC     = new Button();
            this.buttonExp   = new Button();




            this.textBox1.Font = new Font ("Cambria",20,FontStyle.Regular);
            this.textBox1.Location = new Point(12, 38);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(348, 42);
            this.textBox1.TextChanged += new EventHandler(this.txtBx_Changed);

            this.button0.BackColor =SystemColors.ControlDark;
            this.button0.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button0.Location = new Point(12, 274);
            this.button0.Name = "button0";
            this.button0.Size = new Size(65, 52);
            this.button0.Text = "0";

            this.button0.Click += new EventHandler(this.btn0_Click);



            this.button1.BackColor = SystemColors.ControlDark;
            this.button1.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button1.Location = new Point(12, 99);
            this.button1.Name = "button1";
            this.button1.Size = new Size(65, 52);
            this.button1.Text = "1";
            this.button1.Click += new EventHandler(this.btn1_Click);


            this.button2.BackColor = SystemColors.ControlDark;
            this.button2.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button2.Location = new Point(83, 99);
            this.button2.Name = "button2";
            this.button2.Size = new Size(65, 52);
            this.button2.Text = "2";
            this.button2.Click += new EventHandler(this.btn2_Click);

            this.button3.BackColor = SystemColors.ControlDark;
            this.button3.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button3.Location = new Point(154, 99);
            this.button3.Name = "button3";
            this.button3.Size = new Size(65, 52);
            this.button3.Text = "3";
            this.button3.Click += new EventHandler(this.btn3_Click);

            this.button4.BackColor = SystemColors.ControlDark;
            this.button4.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button4.Location = new Point(12, 158);
            this.button4.Name = "button4";
            this.button4.Size = new Size(65, 52);
            this.button4.Text = "4";
            this.button4.Click += new EventHandler(this.btn4_Click);

            this.button5.BackColor = SystemColors.ControlDark;
            this.button5.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button5.Location = new Point(83, 158);
            this.button5.Name = "button5";
            this.button5.Size = new Size(65, 52);
            this.button5.Text = "5";
            this.button5.Click += new EventHandler(this.btn5_Click);


            this.button6.BackColor = SystemColors.ControlDark;
            this.button6.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button6.Location = new Point(154, 158);
            this.button6.Name = "button6";
            this.button6.Size = new Size(65, 52);
            this.button6.Text = "6";
            this.button6.Click += new EventHandler(this.btn6_Click);


            this.button7.BackColor = SystemColors.ControlDark;
            this.button7.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button7.Location = new Point(12, 216);
            this.button7.Name = "button7";
            this.button7.Size = new Size(65, 52);
            this.button7.Text = "7";
            this.button7.Click += new EventHandler(this.btn7_Click);


            this.button8.BackColor = SystemColors.ControlDark;
            this.button8.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button8.Location = new Point(83, 216);
            this.button8.Name = "button8";
            this.button8.Size = new Size(65, 52);
            this.button8.Text = "8";
            this.button8.Click += new EventHandler(this.btn8_Click);


            this.button9.BackColor = SystemColors.ControlDark;
            this.button9.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.button9.Location = new Point(154, 216);
            this.button9.Name = "button9";
            this.button9.Size = new Size(65, 52);
            this.button9.Text = "9";
            this.button9.Click += new EventHandler(this.btn9_Click);


            this.buttonDot.BackColor = SystemColors.ControlDark;
            this.buttonDot.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonDot.Location = new Point(83, 274);
            this.buttonDot.Name = "buttonDot";
            this.buttonDot.Size = new Size(65, 52);
            this.buttonDot.Text = ".";
            this.buttonDot.Click += new EventHandler(this.btnDot_Click);


            this.buttonMulti.BackColor = SystemColors.ControlDark;
            this.buttonMulti.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonMulti.Location = new Point(225, 158);
            this.buttonMulti.Name = "buttonMulti";
            this.buttonMulti.Size = new Size(65, 52);
            this.buttonMulti.Text = "*";
            this.buttonMulti.Click += new EventHandler(this.btnMulti_Click);


            this.buttonDiv.BackColor = SystemColors.ControlDark;
            this.buttonDiv.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonDiv.Location = new Point(225, 216);
            this.buttonDiv.Name = "buttonDiv";
            this.buttonDiv.Size = new Size(65, 52);
            this.buttonDiv.Text = "/";
            this.buttonDiv.Click += new EventHandler(this.btnDiv_Click);


            this.buttonM.BackColor = SystemColors.ControlDark;
            this.buttonM.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonM.Location = new Point(225, 274);
            this.buttonM.Name = "buttonM";
            this.buttonM.Size = new Size(65, 52);
            this.buttonM.Text = "_";
            this.buttonM.Click += new EventHandler(this.btnM_Click);


            this.buttonP.BackColor = SystemColors.ControlDark;
            this.buttonP.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonP.Location = new Point(296, 99);
            this.buttonP.Name = "buttonP";
            this.buttonP.Size = new Size(64, 109);
            this.buttonP.Text = "+";
            this.buttonP.Click += new EventHandler(this.btnP_Click);


            this.buttonExp.BackColor = SystemColors.ControlDark;
            this.buttonExp.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonExp.Location = new Point(154, 274);
            this.buttonExp.Name = "buttonExp";
            this.buttonExp.Size = new Size(65, 52);
            this.buttonExp.Text = "^";
            this.buttonExp.Click += new EventHandler(this.btnExp_Click);


            this.buttonEq.BackColor = SystemColors.ControlDark;
            this.buttonEq.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonEq.Location = new Point(296, 218);
            this.buttonEq.Name = "buttonEq";
            this.buttonEq.Size = new Size(64, 108);
            this.buttonEq.Text = "=";
            this.buttonEq.Click += new EventHandler(this.btnEq_Click);

            this.buttonC.BackColor = SystemColors.ControlDark;
            this.buttonC.Font = new Font("Cambria", 20, FontStyle.Regular);
            this.buttonC.Location = new Point(225, 99);
            this.buttonC.Name = "buttonC";
            this.buttonC.Size = new Size(65, 52);
            this.buttonC.Text = "C";
            this.buttonC.Click += new EventHandler(this.btnC_Click);

            this.ClientSize = new Size(372, 335);
            this.MaximizeBox = true;
            this.MinimizeBox = true;

            this.Controls.AddRange(new Control[] { textBox1, button0, button1, button2, button3, button4, button5,
                                                   button6, button7, button8, button9, buttonC, buttonDiv,
                                                   buttonDot, buttonEq, buttonExp, buttonM, buttonMulti, buttonP });


            this.Text = "Calculator";
            this.BackColor = Color.Black;
          


        }
    }
}
