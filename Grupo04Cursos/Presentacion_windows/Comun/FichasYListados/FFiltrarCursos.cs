using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Diálogo modal que permite configurar criterios combinables de filtrado sobre cursos y genera el predicado <see cref="Predicate{Curso}"/> correspondiente.
    /// </summary>
    public partial class FFiltrarCursos : Form
    {
        /// <summary>
        /// Obtiene el predicado generado a partir de los filtros seleccionados por el usuario.
        /// </summary>
        /// <pre>El usuario debe haber confirmado el diálogo pulsando Aceptar con valores válidos.</pre>
        /// <post>Devuelve un delegado <see cref="Predicate{Curso}"/> listo para pasarse a <c>ILNE.filtrarCursos</c>.</post>
        public Predicate<Curso> Criterio { get; private set; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FFiltrarCursos"/> y configura sus controles visuales y botones predeterminados.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>El formulario queda inicializado con el título "Filtrar cursos" y los botones Aceptar y Cancelar configurados.</post>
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
