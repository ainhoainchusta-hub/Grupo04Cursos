using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Diálogo modal genérico reutilizable para solicitar un código identificativo o clave de búsqueda al usuario.
    /// </summary>
    public partial class FClave : Form
    {
        /// <summary>
        /// Obtiene el texto introducido por el usuario sin espacios en blanco al inicio ni al final.
        /// </summary>
        /// <pre>El cuadro de texto de la clave debe estar inicializado.</pre>
        /// <post>Devuelve una cadena con la clave limpia mediante Trim().</post>
        public string Clave
        {
            get { return this.tbClave.Text.Trim(); }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FClave"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FClave()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el diálogo de petición de clave configurando su título, etiqueta descriptiva y botones predeterminados.
        /// </summary>
        /// <param name="tituloVentana">Título que se mostrará en la barra superior de la ventana modal.</param>
        /// <param name="textoEtiqueta">Texto descriptivo que indica qué dato debe introducir el usuario.</param>
        /// <pre>Los parámetros tituloVentana y textoEtiqueta deben estar inicializados.</pre>
        /// <post>El formulario queda configurado con Enter vinculado a Aceptar y Esc vinculado a Cancelar.</post>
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
