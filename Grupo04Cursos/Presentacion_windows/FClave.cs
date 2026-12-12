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
    public partial class FClave : Form
    {
        public string Clave
        {
            get { return this.tbClave.Text.Trim(); }
        }
        public FClave()
        {
            InitializeComponent();
        }

        public FClave(string tituloVentana, string textoEtiqueta) : this()
        {
            this.Text = tituloVentana;
            this.lblEtiqueta.Text = textoEtiqueta;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.tbClave.Text))
            {
                MessageBox.Show("Debe introducir un valor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.tbClave.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
