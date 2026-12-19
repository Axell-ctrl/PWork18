using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Практическая_работа__18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void HandleError(Exception ex)
        {
            MessageBox.Show("Проверьте правильность введённых данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            textBoxX.Clear();
            textBoxA.Clear();
            textBoxB.Clear();
            textBoxY.Clear();
        }
        private void btnResult_Click(object sender, EventArgs e)
        {
            try
            {
                double x, a, b, y;
                double v1, v2, v3, v4, v5, v6, v7, v8, v9;

                x = Double.Parse(textBoxX.Text);
                a = Double.Parse(textBoxA.Text);
                b = Double.Parse(textBoxB.Text);

                v1 = Math.Log(x);
                v2 = Math.Pow(v1, 2);
                v3 = Math.Pow(x, 2);
                v4 = Math.Sqrt(b + v3);
                v5 = Math.Pow(a, 2);
                v6 = Math.Cos(v5);
                v7 = Math.Exp(x);
                v8 = Math.Exp(-x);
                v9 = (v7 + v8) / 2;
                y = (v2 - v6 + v4) / v9;

                y = Math.Round(y, 2);
                textBoxY.Text = y.ToString();
            }
            catch (FormatException fex) 
            {
                HandleError(fex);
            }
            catch (OverflowException ofex)
            {
                HandleError(ofex);
            }
            catch (Exception ex) 
            { 
                HandleError(ex); 
            }
        }

        private void textBoxX_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxX, "Введите значение x");
        }

        private void textBoxA_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxA, "Введите значение a");
        }
        private void textBoxB_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxB, "Введите значение b");
        }
        private void textBoxY_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBoxY, "Здесь выводится значение выражения y");
        }
        private void btnResult_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnResult, "Выполнить расчёт");
        }
        private void btnExit_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btnExit, "Закрывает программу");
        }
        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAbout newForm = new FormAbout();
            newForm.Show();
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBoxX.Clear();
            textBoxA.Clear();
            textBoxB.Clear();
            textBoxY.Clear();
        }

        private void вычислитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnResult_Click(sender, e);
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnExit_Click(sender, e);
        }

    }
}
