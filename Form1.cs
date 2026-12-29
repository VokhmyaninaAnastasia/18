using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace работа_18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 newF = new Form2();
            newF.Show();
        }

        private void очиститьToolStripMenuItem_MouseHover(object sender, EventArgs e)
        {
            textBox1_Date1.Clear();
            textBox2_Date2.Clear();
            textBox3_Date3.Clear();
            textBox4_Result1.Clear();
        }

        private void выходToolStripMenuItem_MouseHover(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_Close1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox1_Date1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBox1_Date1, "Введите число" );
        }

        private void textBox2_Date2_MouseHover(object sender, EventArgs e)
        {
            toolTip2.SetToolTip(textBox2_Date2, "Введите число");
        }

        private void textBox3_Date3_MouseHover(object sender, EventArgs e)
        {
            toolTip3.SetToolTip(textBox3_Date3, "Введите число");
        }

        private void textBox4_Result1_MouseHover(object sender, EventArgs e)
        {
            toolTip4.SetToolTip(textBox4_Result1, "Результат ваших расчётов");
        }

        private void btn_Close1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btn_Close1, "Выход из приложения");
        }

        private void btn_Math1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btn_Math1, "Выполните расчет");
        }

        private void btn_Math1_Click(object sender, EventArgs e)
        {
            try
            {
                double v1, v2, v3, v4, v5, v6, v7;
                double a = double.Parse(textBox1_Date1.Text);
                double b = double.Parse(textBox2_Date2.Text);
                double c = double.Parse(textBox3_Date3.Text);
                v1 = Math.Pow(10, 1.0 / 3.0);                  // кубический корень из 10: 10^(1/3)
                v2 = Math.Pow(a, 1.0 / (3.0 * Math.Abs(b)));   // a^(1 / (3*|b|))
                v3 = Math.Pow(b, 4.0);                         // b^4
                v4 = Math.Sqrt(c);                             // c^(1/2)
                v5 = v2 * v3 * v4;                             // произведение степеней
                v6 = v1 + v5;                                  // аргумент логарифма
                v7 = Math.Log10(v6);                           // lg(...) — десятичный логарифм
                double exponent = a * b / Math.Pow(c, 2.0);    // abc^(-2) = a*b / c^2
                double S = v7 + Math.Exp(exponent);            // итоговый результат s
                S = Math.Round(S, 3, MidpointRounding.AwayFromZero);
                textBox4_Result1.Text = S.ToString();
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Проверьте правильность введенных данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1_Date1.Clear();
                textBox2_Date2.Clear();
                textBox3_Date3.Clear();
                textBox4_Result1.Clear();
            }
        }
    }
}
