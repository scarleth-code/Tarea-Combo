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
    public partial class FrmColor : Form
    {
        public FrmColor()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        { }
            

        private void cmbcolor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbcolor.Text == "Amarillo")
            {
                this.BackColor = Color.Yellow;
            }
            else if (cmbcolor.Text == "Verde")
            {
                this.BackColor = Color.Green;
            }
            else
            {
                this.BackColor = Color.Orange;
            }

            
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmColor_Load(object sender, EventArgs e)
        {

        }
    }
}
