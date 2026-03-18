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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbtipo.Items.Add("Dolares a Lempiras");
            cmbtipo.Items.Add("Lempiras a Dolares");
        }

        private void btConvertir_Click(object sender, EventArgs e)
        {
            double cantidad;
            double Resultado;

            cantidad = Convert.ToDouble(txtCantidad.Text);

            if (cmbtipo.Text == "Dolares a Lempiras")
            {
                Resultado = cantidad * 26.57;
                txtResultado.Text = Resultado + "Lempiras".ToString();

            }
            if (cmbtipo.Text == "Lempiras a Dolares")
            {
                Resultado = cantidad / 26.57;
                txtResultado.Text = Resultado.ToString("f4") + "Dolares";
            }
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "Esta seguro que desea salir", "Confirmacion",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (Salir == DialogResult.Yes)
                this.Close();
        }

        private void cmbtipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCantidad.Clear();
            txtResultado.Clear();
            txtCantidad.Focus();
        }
    }
}
