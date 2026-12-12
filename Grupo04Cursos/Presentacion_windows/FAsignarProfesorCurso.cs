using ILN;
using MD;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FAsignarProfesorCurso : Form
    {
        private readonly ILNG lng;

        public FAsignarProfesorCurso()
        {
            InitializeComponent();
        }

        public FAsignarProfesorCurso(ILNG lng) : this()
        {
            this.lng = lng ?? throw new ArgumentNullException(nameof(lng));
            this.Text = "Asignación Docente y Cursos por Profesor";
            this.CancelButton = this.btnCerrar;
            CargarCombos();
        }

        private void CargarCombos()
        {
            List<Profesor> profesores = this.lng.obtenerTodosLosProfesores();
            this.cbProfesores.DisplayMember = "Nombre";
            this.cbProfesores.ValueMember = "Login";
            this.cbProfesores.DataSource = profesores;

            List<Curso> cursos = this.lng.obtenerCursos();
            this.cbCursos.DisplayMember = "Titulo";
            this.cbCursos.ValueMember = "Codigo";
            this.cbCursos.DataSource = cursos;
        }

        private void ActualizarCursosDelProfesor()
        {
            this.lbCursosImpartidos.Items.Clear();
            if (this.cbProfesores.SelectedValue is string loginProf)
            {
                List<Curso> cursosProf = this.lng.consultarCursosDeProfesor(loginProf);
                foreach (Curso c in cursosProf)
                {
                    this.lbCursosImpartidos.Items.Add($"[{c.Codigo}] {c.Titulo} ({c.NumeroHoras}h)");
                }
            }
        }

        private void cbProfesores_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarCursosDelProfesor();
        }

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
    }
}
