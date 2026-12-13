using ILN;
using MD;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal para gestionar la asignación docente entre profesores y cursos, así como consultar los cursos impartidos por cada profesor.
    /// </summary>
    public partial class FAsignarProfesorCurso : Form
    {
        private readonly ILNG lng;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FAsignarProfesorCurso"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FAsignarProfesorCurso()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el formulario de asignación docente vinculándolo con la lógica de negocio del gestor y cargando los desplegables de profesores y cursos.
        /// </summary>
        /// <param name="lng">Interfaz de lógica de negocio específica del gestor (<see cref="ILNG"/>).</param>
        /// <pre>El parámetro lng no debe ser null.</pre>
        /// <post>Los desplegables de profesores y cursos quedan cargados y se muestran los cursos del profesor seleccionado inicialmente.</post>
        public FAsignarProfesorCurso(ILNG lng) : this()
        {
            this.lng = lng ?? throw new ArgumentNullException(nameof(lng));
            this.Text = "Asignación Docente y Cursos por Profesor";
            this.CancelButton = this.btnCerrar;
            CargarCombos();
        }

        private void CargarCombos()
        {
            this.cbProfesores.DisplayMember = "Nombre";
            this.cbProfesores.ValueMember = "Login";
            this.cbProfesores.DataSource = this.lng.obtenerTodosLosProfesores();

            this.cbCursos.DisplayMember = "Titulo";
            this.cbCursos.ValueMember = "Codigo";
            this.cbCursos.DataSource = this.lng.obtenerCursos();
        }

        private void ActualizarCursosDelProfesor()
        {
            this.lbCursosImpartidos.Items.Clear();
            if (this.cbProfesores.SelectedValue is string loginProf)
            {
                foreach (Curso c in this.lng.consultarCursosDeProfesor(loginProf))
                {
                    this.lbCursosImpartidos.Items.Add($"[{c.Codigo}] {c.Titulo} ({c.NumeroHoras}h)");
                }
            }
        }

        private void cbProfesores_SelectedIndexChanged(object sender, EventArgs e) => ActualizarCursosDelProfesor();

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            if (cbProfesores.SelectedValue is string loginProf && cbCursos.SelectedValue is string codCurso)
            {
                try
                {
                    this.lng.asignarProfesorACurso(loginProf, codCurso);
                    MessageBox.Show("Profesor asignado correctamente al curso.", "Asignación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarCursosDelProfesor();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error al asignar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (cbProfesores.SelectedValue is string loginProf && cbCursos.SelectedValue is string codCurso)
            {
                try
                {
                    this.lng.quitarProfesorDeCurso(loginProf, codCurso);
                    MessageBox.Show("Profesor desvinculado del curso.", "Desasignación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ActualizarCursosDelProfesor();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error al quitar profesor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FAsignarProfesorCurso_Load(object sender, EventArgs e)
        {

        }
    }
}
