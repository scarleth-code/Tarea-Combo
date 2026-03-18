using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conversion
{
    public partial class FrmAreas : Form
    {
        public FrmAreas()
        {
            InitializeComponent();
        }

        private void FrmAreas_Load(object sender, EventArgs e)
        {
          
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double n1 = Convert.ToDouble(txtn1.Text);
            double n2 = Convert.ToDouble(txtn2.Text);
            double area = 0;

            if (cmbfig.Text == "Cuadrado")
            {
                area = n1 * n1;
            }
            else if (cmbfig.Text == "Rectangulo")
            {
                area = n1 * n2;
            }
            else if (cmbfig.Text == "Triangulo")
            {
                area = n1 * n2 / 2;
            }
            else
            {
                MessageBox.Show("Elige una figura  "); return;

            }
            txtResulytado.Text = area.ToString();

        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            txtn1.Text = "";
            txtn2.Text = "";
            txtResulytado.Text = "";
            txtn1.Focus();
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "Esta seguro que desea salir", "Confirmacion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Salir == DialogResult.Yes)
                this.Close();
        }
    }
}
