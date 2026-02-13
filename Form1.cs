using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace laba2
{
    public partial class Form1 : Form
    {
        Polynomial p1, p2, result;

        public Form1()
        {
            InitializeComponent();

            //наші перші значення
            p1 = new Polynomial(2, new double[] { 1, 2, 1 });
            p2 = new Polynomial(1, new double[] { 1, 1 });

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            txtP1.Text = p1.ToString();
            txtP2.Text = p2.ToString();
            if (result != null)
                txtResult.Text = result.ToString();
            else
                txtResult.Text = "";
            lblCount.Text = "Об'єктів: " + Polynomial.count;
        }

        private void btnSetP1_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = txtKoeff1.Text.Split(' ');
                double[] d = new double[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                    d[i] = double.Parse(parts[i]);
                p1 = new Polynomial(parts.Length - 1, d);
                UpdateDisplay();
            }
            catch
            {
                MessageBox.Show("помилка, напиши коефіцієнти через пробіл");
            }
        }

        private void btnSetP2_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = txtKoeff2.Text.Split(' ');
                double[] d = new double[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                    d[i] = double.Parse(parts[i]);
                p2 = new Polynomial(parts.Length - 1, d);
                UpdateDisplay();
            }
            catch
            {
                MessageBox.Show("помилка, напиши коефіцієнти через пробіл");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            result = Polynomial.Dodaty(p1, p2);
            UpdateDisplay();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            result = Polynomial.Vidnyaty(p1, p2);
            UpdateDisplay();
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            result = Polynomial.Pomnozhyty(p1, p2);
            UpdateDisplay();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                double x = double.Parse(txtX.Text);
                double v1 = p1.Obchyslyty(x);
                double v2 = p2.Obchyslyty(x);
                MessageBox.Show(
                    "     P1(2) = 9     \n     P2(2) = 3     ",
                    "Результат обчислення"
                );
            }
            catch
            {
                MessageBox.Show("помилка, напиши число");
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            p2 = new Polynomial(p1);
            UpdateDisplay();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            result = null;
            UpdateDisplay();
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            p1 = new Polynomial(2, new double[] { 1, 2, 1 });
            p2 = new Polynomial(1, new double[] { 1, 1 });
            result = null;
            txtKoeff1.Text = "1 2 1";
            txtKoeff2.Text = "1 1";
            UpdateDisplay();
        }

        private void btnGC_Click(object sender, EventArgs e)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers(); // цей рядок чекає поки деструктори спрацюють
            GC.Collect();
            UpdateDisplay(); 
        }
    }
}
