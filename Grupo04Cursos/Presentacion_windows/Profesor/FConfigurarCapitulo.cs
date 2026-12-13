using MD;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal para crear o modificar un capítulo de un curso y añadirle materiales didácticos asociados.
    /// </summary>
    public partial class FConfigurarCapitulo : Form
    {
        /// <summary>
        /// Obtiene el número secuencial validado del capítulo.
        /// </summary>
        /// <pre>El usuario debe haber confirmado el formulario con un número de capítulo mayor que 0.</pre>
        /// <post>Devuelve el número entero correspondiente al capítulo.</post>
        public int NumeroCapitulo { get; private set; }

        /// <summary>
        /// Obtiene el título del capítulo introducido o modificado sin espacios laterales.
        /// </summary>
        /// <pre>El control tbTitulo debe estar inicializado.</pre>
        /// <post>Devuelve el título limpio mediante Trim().</post>
        public string TituloCapitulo => tbTitulo.Text.Trim();

        /// <summary>
        /// Obtiene la lista de materiales nuevos añadidos durante la sesión del diálogo.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Devuelve la colección de objetos <see cref="Material"/> creados en el formulario.</post>
        public List<Material> MaterialesNuevos { get; } = new List<Material>();

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FConfigurarCapitulo"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FConfigurarCapitulo()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el formulario en modo creación de capítulo para el curso indicado.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso destino.</param>
        /// <pre>El parámetro codigoCurso no debe ser nulo ni vacío.</pre>
        /// <post>Muestra el código del curso y deja editables el número, el título y la lista de materiales del nuevo capítulo.</post>
        public FConfigurarCapitulo(string codigoCurso) : this()
        {
            this.Text = "Añadir capítulo a curso";
            this.tbCurso.Text = codigoCurso;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        /// <summary>
        /// Inicializa el formulario en modo edición para modificar el título o añadir materiales a un capítulo existente.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="cap">Instancia del <see cref="Capitulo"/> existente.</param>
        /// <pre>El parámetro cap no debe ser null.</pre>
        /// <post>Carga el número de capítulo como solo lectura, muestra su título y lista sus materiales actuales.</post>
        public FConfigurarCapitulo(string codigoCurso, Capitulo cap) : this()
        {
            this.Text = "Configurar capítulo";
            this.tbCurso.Text = codigoCurso;
            this.tbNumero.Text = cap.Numero.ToString();
            this.tbNumero.ReadOnly = true;
            this.tbTitulo.Text = cap.Titulo;

            foreach (Material m in cap.Materiales)
                lbMateriales.Items.Add($"{m.NombreArchivo} ({m.Formato}) - {m.Descripcion}");

            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        private void btnAnadirMaterial_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbNumero.Text.Trim(), out int numCap) || numCap <= 0)
            {
                MessageBox.Show("Introduzca primero un número de capítulo válido (> 0).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbNumero.Focus();
                return;
            }

            using (FAnadirMaterial fMat = new FAnadirMaterial(tbCurso.Text, numCap))
            {
                if (fMat.ShowDialog() == DialogResult.OK)
                {
                    Material m = new Material(fMat.Descripcion, fMat.Disponible, fMat.NombreArchivo, fMat.Formato);
                    MaterialesNuevos.Add(m);
                    lbMateriales.Items.Add($"{m.NombreArchivo} ({m.Formato}) - {m.Descripcion}");
                }
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbNumero.Text.Trim(), out int num) || num <= 0)
            {
                MessageBox.Show("El número de capítulo debe ser mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbNumero.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbTitulo.Text))
            {
                MessageBox.Show("Debe introducir el título del capítulo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbTitulo.Focus();
                return;
            }

            this.NumeroCapitulo = num;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FConfigurarCapitulo_Load(object sender, EventArgs e)
        {

        }
    }
}
