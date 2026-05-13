using System;
using System.Windows.Forms;

namespace CalculadoraSimples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            rdbSomar.Checked = true;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double x, y, total;

            if (double.TryParse(txtX.Text, out x) == false)
            {
                MessageBox.Show("Informe um valor válido", "Calculadora",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtX.Clear();
                txtX.Focus();
                return;
            }

            if (double.TryParse(txtY.Text, out y) == false)
            {
                MessageBox.Show("Informe um valor válido", "Calculadora",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtY.Clear();
                txtY.Focus();
                return;
            }

            if (rdbSomar.Checked)
                total = x + y;
            else if (rdbSubtrair.Checked)
                total = x - y;
            else if (rdbMultiplicar.Checked)
                total = x * y;
            else
            {
                if (y == 0)
                {
                    txtTotal.Text = "Divisão por zero";
                    return;
                }
                total = x / y;
            }

            txtTotal.Text = total.ToString();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtTotal.Clear();
            txtX.Clear();
            txtY.Clear();
            txtX.Focus();
            rdbSomar.Checked = true;
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
