using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Diálogo modal reutilizable para introducir o editar los datos de un material didáctico asociado a un capítulo.
    /// </summary>
    public partial class FAnadirMaterial : Form
    {
        /// <summary>
        /// Obtiene la descripción del material introducida por el usuario sin espacios laterales.
        /// </summary>
        /// <pre>El control tbDescripcion debe estar inicializado.</pre>
        /// <post>Devuelve la descripción limpia mediante Trim().</post>
        public string Descripcion => tbDescripcion.Text.Trim();

        /// <summary>
        /// Obtiene el nombre de archivo del material sin espacios laterales.
        /// </summary>
        /// <pre>El control tbNombreArchivo debe estar inicializado.</pre>
        /// <post>Devuelve el nombre del archivo limpio mediante Trim().</post>
        public string NombreArchivo => tbNombreArchivo.Text.Trim();

        /// <summary>
        /// Indica si el material está marcado como disponible para los alumnos.
        /// </summary>
        /// <pre>El control rbDispSi debe estar inicializado.</pre>
        /// <post>Devuelve <c>true</c> si está marcada la disponibilidad; <c>false</c> en caso contrario.</post>
        public bool Disponible => rbDispSi.Checked;

        /// <summary>
        /// Obtiene el formato de archivo seleccionado en el grupo de opciones.
        /// </summary>
        /// <pre>Los controles de selección de formato deben estar inicializados.</pre>
        /// <post>Devuelve el valor correspondiente de la enumeración <see cref="FormatoArchivo"/>.</post>
        public FormatoArchivo Formato
        {
            get
            {
                if (rbMp3.Checked) return FormatoArchivo.Mp3;
                if (rbMp4.Checked) return FormatoArchivo.Mp4;
                if (rbJpg.Checked) return FormatoArchivo.Jpg;
                return FormatoArchivo.Pdf;
            }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FAnadirMaterial"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FAnadirMaterial()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el formulario en modo alta de material mostrando el curso y capítulo de destino.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso al que pertenece el capítulo.</param>
        /// <param name="numCapitulo">Número del capítulo donde se añadirá el material.</param>
        /// <pre>codigoCurso debe estar inicializado y numCapitulo debe ser mayor que 0.</pre>
        /// <post>Muestra los datos identificativos del curso y capítulo y habilita todos los campos del material.</post>
        public FAnadirMaterial(string codigoCurso, int numCapitulo) : this()
        {
            this.Text = "Añadir material a capítulo";
            this.tbCurso.Text = codigoCurso;
            this.tbCapitulo.Text = numCapitulo.ToString();
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        /// <summary>
        /// Inicializa el formulario en modo edición para modificar la descripción y disponibilidad de un material existente.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="materialExistente">Instancia de <see cref="Material"/> con los datos actuales.</param>
        /// <pre>El parámetro materialExistente no debe ser null.</pre>
        /// <post>Carga los valores actuales del material y bloquea el nombre de archivo y el formato como atributos inmutables.</post>
        public FAnadirMaterial(string codigoCurso, int numCapitulo, Material materialExistente) : this(codigoCurso, numCapitulo)
        {
            this.Text = "Modificar material";
            this.tbNombreArchivo.Text = materialExistente.NombreArchivo;
            this.tbNombreArchivo.ReadOnly = true;
            this.tbDescripcion.Text = materialExistente.Descripcion;
            this.rbDispSi.Checked = materialExistente.Disponible;
            this.rbDispNo.Checked = !materialExistente.Disponible;

            this.gbFormato.Enabled = false;
            this.rbMp3.Checked = (materialExistente.Formato == FormatoArchivo.Mp3);
            this.rbMp4.Checked = (materialExistente.Formato == FormatoArchivo.Mp4);
            this.rbJpg.Checked = (materialExistente.Formato == FormatoArchivo.Jpg);
            this.rbPdf.Checked = (materialExistente.Formato == FormatoArchivo.Pdf);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDescripcion.Text))
            {
                MessageBox.Show("Debe introducir una descripción para el material.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbDescripcion.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbNombreArchivo.Text))
            {
                MessageBox.Show("Debe introducir el nombre del archivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbNombreArchivo.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FAnadirMaterial_Load(object sender, EventArgs e)
        {

        }
    }
}
