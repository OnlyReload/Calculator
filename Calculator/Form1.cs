using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class TextBox : Form
    {
        public TextBox()
        {
            InitializeComponent();
        }
        private void EvaluateExpression()
        {
            try
            {
                object result1 = new DataTable().Compute(textBox1.Text, null);
                result.Text = result1.ToString();
            }
            catch
            {
                result.Text = "Error";
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text += buttondivide.Text;
            result.Text = textBox1.Text;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text += buttonminus.Text;
            result.Text = textBox1.Text;
        }

        private void button0_Click(object sender, EventArgs e)
        {
            textBox1.Text += button0.Text;
            EvaluateExpression();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += button1.Text;
            EvaluateExpression();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += button2.Text;
            EvaluateExpression();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += button3.Text;
            EvaluateExpression();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += button4.Text;
            EvaluateExpression();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += button5.Text;
            EvaluateExpression();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += button6.Text;
            EvaluateExpression();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += button7.Text;
            EvaluateExpression();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += button8.Text;
            EvaluateExpression();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += button9.Text;
            EvaluateExpression();
        }


        private void buttonplus_Click(object sender, EventArgs e)
        {
            textBox1.Text += buttonplus.Text;
            result.Text = textBox1.Text;
        }

        private void buttonmultiply_Click(object sender, EventArgs e)
        {
            textBox1.Text += buttonmultiply.Text;
            result.Text = textBox1.Text;
        }

        private void buttonequals_Click(object sender, EventArgs e)
        {
            try
            {
                object result1 = new DataTable().Compute(textBox1.Text, null);
                result.Text = result1.ToString();
            }
            catch
            {
                result.Text = "Error";
            }
        }
    }
}
