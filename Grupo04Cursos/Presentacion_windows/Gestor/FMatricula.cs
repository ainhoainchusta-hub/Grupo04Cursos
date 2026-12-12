using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FMatricula : Form
    {
        public Curso CursoSeleccionado => cbCurso.SelectedItem as Curso;
        public Alumno AlumnoSeleccionado => cbAlumno.SelectedItem as Alumno;

        public FMatricula()
        {
            InitializeComponent();
        }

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
    }
}
