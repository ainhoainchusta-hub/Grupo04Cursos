using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FLogin : Form
    {
        public FLogin()
        {
            InitializeComponent();
            this.Text = "Loguearse";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.textBox1.Text))
            {
                MessageBox.Show("Debe introducir el login.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(this.textBox2.Text))
            {
                MessageBox.Show("Debe introducir la contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.textBox2.Focus();
                return;
            }
            this.DialogResult = DialogResult.OK;
        }
    }
}