using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FFiltrarCursos : Form
    {
        public Predicate<Curso> Criterio { get; private set; }

        public FFiltrarCursos()
        {
            InitializeComponent();
            this.Text = "Filtrar cursos";
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            bool soloHab = chkSoloHabilitados.Checked;
            double precioMax = double.MaxValue;
            int horasMin = 0;

            if (chkPrecioMax.Checked)
            {
                if (!double.TryParse(tbPrecioMax.Text.Trim(), out precioMax) || precioMax < 0)
                {
                    MessageBox.Show("Introduzca un precio máximo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbPrecioMax.Focus();
                    return;
                }
            }

            if (chkHorasMin.Checked)
            {
                if (!int.TryParse(tbHorasMin.Text.Trim(), out horasMin) || horasMin < 0)
                {
                    MessageBox.Show("Introduzca un número mínimo de horas válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbHorasMin.Focus();
                    return;
                }
            }

            this.Criterio = c =>
                (!soloHab || c.Habilitado) &&
                (!chkPrecioMax.Checked || c.Precio <= precioMax) &&
                (!chkHorasMin.Checked || c.NumeroHoras >= horasMin);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
