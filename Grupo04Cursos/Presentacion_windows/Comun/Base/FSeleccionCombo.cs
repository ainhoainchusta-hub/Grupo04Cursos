using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Diálogo modal genérico para consultar elementos mediante un desplegable o seleccionar uno de ellos.
    /// </summary>
    public partial class FSeleccionCombo : Form
    {
        private Func<object, string> obtenerDetalle;

        /// <summary>
        /// Obtiene el objeto actualmente seleccionado en el cuadro combinado.
        /// </summary>
        /// <pre>El control cbClave debe estar inicializado.</pre>
        /// <post>Devuelve el elemento seleccionado o null si no hay selección activa.</post>
        public object ElementoSeleccionado
        {
            get { return this.cbClave.SelectedItem; }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FSeleccionCombo"/> con sus controles visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los componentes gráficos del formulario quedan inicializados.</post>
        public FSeleccionCombo()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el diálogo desplegable cargando una colección de elementos y configurando su modo de consulta o selección.
        /// </summary>
        /// <param name="tituloVentana">Título de la ventana modal.</param>
        /// <param name="etiquetaClave">Texto descriptivo situado junto al desplegable.</param>
        /// <param name="etiquetaDetalle">Texto descriptivo situado junto al cuadro de detalle.</param>
        /// <param name="elementos">Colección de objetos que poblarán el desplegable.</param>
        /// <param name="propiedadMostrar">Nombre de la propiedad pública de cada elemento que se mostrará en el desplegable.</param>
        /// <param name="extractorDetalle">Función delegada que genera el texto de detalle a partir del elemento seleccionado.</param>
        /// <param name="modoSeleccion">Indica si el formulario permite confirmar una selección (true) o actúa solo como consulta (false).</param>
        /// <pre>La colección elementos no debe ser null y propiedadMostrar debe corresponder a una propiedad válida de sus elementos.</pre>
        /// <post>El desplegable queda cargado con los elementos, se muestra el detalle del primer ítem y los botones quedan ajustados al modo.</post>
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
