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
    public partial class FSeleccionCombo : Form
    {
        private Func<object, string> obtenerDetalle;

        public object ElementoSeleccionado
        {
            get { return this.cbClave.SelectedItem; }
        }

        public FSeleccionCombo()
        {
            InitializeComponent();
        }

        public FSeleccionCombo(
            string tituloVentana,
            string etiquetaClave,
            string etiquetaDetalle,
            IEnumerable<object> elementos,
            string propiedadMostrar,
            Func<object, string> extractorDetalle,
            bool modoSeleccion = false) : this()
        {
            this.Text = tituloVentana;
            this.lblClave.Text = etiquetaClave;
            this.lblDetalle.Text = etiquetaDetalle;
            this.obtenerDetalle = extractorDetalle;

            this.cbClave.DisplayMember = propiedadMostrar;
            this.cbClave.DataSource = elementos.ToList();

            this.btnAceptar.Visible = modoSeleccion;
            this.CancelButton = this.btnCancelar;
            if (modoSeleccion)
            {
                this.AcceptButton = this.btnAceptar;
                this.btnCancelar.Text = "Cancelar";
            }

            ActualizarDetalle();
        }

        private void cbClave_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarDetalle();
        }
        private void ActualizarDetalle()
        {
            if (cbClave.SelectedItem != null && obtenerDetalle != null)
                tbDetalle.Text = obtenerDetalle(cbClave.SelectedItem);
            else
                tbDetalle.Text = string.Empty;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cbClave.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un elemento.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
