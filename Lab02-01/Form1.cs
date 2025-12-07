using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txtNumber1.Text);
                float number2 = float.Parse(txtNumber2.Text);
                float result = number1 + number2;
                txtAnswer.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber1.Clear();
                txtNumber2.Clear();
                txtAnswer.Clear();
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txtNumber1.Text);
                float number2 = float.Parse(txtNumber2.Text);
                float result = number1 - number2;
                txtAnswer.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber1.Clear();
                txtNumber2.Clear();
                txtAnswer.Clear();
            }
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txtNumber1.Text);
                float number2 = float.Parse(txtNumber2.Text);
                float result = number1 * number2;
                txtAnswer.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber1.Clear();
                txtNumber2.Clear();
                txtAnswer.Clear();
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txtNumber1.Text);
                float number2 = float.Parse(txtNumber2.Text);

                if (number2 == 0)
                {
                    MessageBox.Show("Lỗi", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAnswer.Text = "ERROR";
                    return;
                }

                float result = number1 / number2;
                txtAnswer.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber1.Clear();
                txtNumber2.Clear();
                txtAnswer.Clear();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
