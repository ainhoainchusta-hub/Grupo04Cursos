using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Diálogo modal para seleccionar un curso y un alumno en operaciones de matriculación o desmatriculación.
    /// </summary>
    public partial class FMatricula : Form
    {
        /// <summary>
        /// Obtiene el curso seleccionado actualmente en el desplegable de cursos.
        /// </summary>
        /// <pre>El desplegable cbCurso debe estar inicializado.</pre>
        /// <post>Devuelve la instancia de <see cref="Curso"/> seleccionada, o null si no hay selección.</post>
        public Curso CursoSeleccionado => cbCurso.SelectedItem as Curso;

        /// <summary>
        /// Obtiene el alumno seleccionado actualmente en el desplegable de alumnos.
        /// </summary>
        /// <pre>El desplegable cbAlumno debe estar inicializado.</pre>
        /// <post>Devuelve la instancia de <see cref="Alumno"/> seleccionada, o null si no hay selección.</post>
        public Alumno AlumnoSeleccionado => cbAlumno.SelectedItem as Alumno;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FMatricula"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FMatricula()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el formulario de selección cargando las listas de cursos y alumnos disponibles.
        /// </summary>
        /// <param name="titulo">Título descriptivo de la ventana modal.</param>
        /// <param name="cursos">Colección de cursos disponibles para seleccionar.</param>
        /// <param name="alumnos">Colección de alumnos disponibles para seleccionar.</param>
        /// <pre>Tanto cursos como alumnos deben estar inicializados y no ser null.</pre>
        /// <post>Ambos desplegables quedan cargados mostrando el título del curso y el nombre del alumno, y los botones Aceptar y Cancelar quedan configurados.</post>
        public FMatricula(string titulo, IEnumerable<Curso> cursos, IEnumerable<Alumno> alumnos) : this()
        {
            this.Text = titulo;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;

            cbCurso.DisplayMember = "Titulo";
            cbCurso.DataSource = cursos.ToList();

            cbAlumno.DisplayMember = "Nombre";
            cbAlumno.DataSource = alumnos.ToList();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (CursoSeleccionado == null || AlumnoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un curso y un alumno.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void FMatricula_Load(object sender, EventArgs e)
        {

        }
    }
}
