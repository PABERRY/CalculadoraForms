using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraForms
{
    public partial class Form1 : Form
    {
        bool operadorClicado = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnigual_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                txbTela.Text = dt.Compute(txbTela.Text, "").ToString();
            }
            catch
            {
                MessageBox.Show("Erro");
            }
            if (txbTela.Text == "∞")
            {
                btnLimpar.PerformClick();
                MessageBox.Show("Erro de Calculo");
            }
        }

        private void Numero_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            txbTela.Text += botaoClicado.Text;

            operadorClicado = false;
        }

        private void Operador_Click(object sender, EventArgs e)
        {
            if (operadorClicado == false)
            {

                Button botaoClicado = (Button)sender;

                txbTela.Text += botaoClicado.Text;

                operadorClicado = true;
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txbTela.Text = "";

            operadorClicado = true;
        }
    }
}
