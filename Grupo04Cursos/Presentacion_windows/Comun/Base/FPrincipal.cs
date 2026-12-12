using ILN;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FPrincipal : Form
    {
        protected ILNE ln;

        public bool CambioUsuarioSolicitado
        {
            get;
            private set;
        }

        public FPrincipal()
        {
            InitializeComponent();
        }

        public FPrincipal(ILNE ln) : this()
        {
            this.ln = ln ?? throw new ArgumentNullException(nameof(ln));
            if (this.ln.EmpleadoActual != null)
            {
                this.Text = $"Gestión de cursos - {this.ln.EmpleadoActual.Nombre}";
            }
        }

        private void matricularAlumnoEnCursoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var cursos = ln.obtenerCursos();
            if (cursos.Count == 0)
            {
                MessageBox.Show("No hay cursos disponibles.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FClave fCodCurso = new FClave("Matricular alumno (1/2)", "Código del curso:"))
            {
                if (fCodCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fCodAlumno = new FClave("Matricular alumno (2/2)", "Código del alumno:"))
                {
                    if (fCodAlumno.ShowDialog() != DialogResult.OK) return;
                    try
                    {
                        ln.matricularAlumno(fCodAlumno.Clave, fCodCurso.Clave);
                        MessageBox.Show("Alumno matriculado correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void consultarAlumnoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool repetir;
            do
            {
                repetir = false;
                using (FClave fClave = new FClave("Consultar alumno", "Código alumno:"))
                {
                    if (fClave.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            MD.Alumno alumno = ln.consultarAlumno(fClave.Clave);
                            if (alumno == null)
                            {
                                DialogResult resp = MessageBox.Show(
                                    "¿Quieres introducir otro?",
                                    "No existe un alumno con ese código",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
                                repetir = (resp == DialogResult.Yes);
                            }
                            else
                            {
                                using (FAlumno fAlumno = new FAlumno(alumno, false))
                                {
                                    fAlumno.ShowDialog();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            } while (repetir);
        }

        private void consultarCursosDeUnAlumnoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Cursos de un alumno", "Código alumno:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var cursos = ln.consultarCursosDeAlumno(fClave.Clave);
                        if (cursos.Count == 0)
                        {
                            MessageBox.Show("El alumno no está matriculado en ningún curso.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            string listado = string.Join(Environment.NewLine, cursos.Select(c => $"{c.Codigo} - {c.Titulo}"));
                            MessageBox.Show(listado, $"Cursos del alumno {fClave.Clave}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void listarMisCursosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FMaestroDetalleCursos fListado = new FMaestroDetalleCursos(ln.obtenerCursos(), "Listado de cursos"))
            {
                fListado.ShowDialog();
            }
        }

        private void listarCursosHabilitadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var habilitados = ln.filtrarCursos(c => c.Habilitado);
            using (FMaestroDetalleCursos fListado = new FMaestroDetalleCursos(habilitados, "Cursos habilitados"))
            {
                fListado.ShowDialog();
            }
        }

        private void consultarDetalleDeCursoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Consultar curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MD.Curso curso = ln.consultarCurso(fClave.Clave);
                        if (curso == null)
                            MessageBox.Show("No existe ningún curso con ese código.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            using (FCurso fCurso = new FCurso(curso, false)) { fCurso.ShowDialog(); }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void cOnsultarEstadoDeCursoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Estado de curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        bool hab = ln.obtenerEstadoCurso(fClave.Clave);
                        MessageBox.Show($"El curso '{fClave.Clave}' está {(hab ? "HABILITADO" : "DESHABILITADO")}.",
                            "Estado del curso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void consultarMaterialesDisponiblesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Materiales disponibles", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var mats = ln.consultarMaterialesDisponibles(fClave.Clave);
                        if (mats.Count == 0)
                            MessageBox.Show("No hay materiales disponibles en este curso.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                        {
                            string texto = string.Join(Environment.NewLine, mats.Select(m => $"{m.NombreArchivo} ({m.Formato}) - {m.Descripcion}"));
                            MessageBox.Show(texto, $"Materiales disponibles ({fClave.Clave})", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void cambioDeUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambioUsuarioSolicitado = true;
            this.Close();
        }

        protected void anadirOpcionAlumno(string nombre, EventHandler manejador)
        {
            alumnoToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem(nombre, null, manejador));
        }

        protected void anadirOpcionCursos(string nombre, EventHandler manejador)
        {
            cursosToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem(nombre, null, manejador));
        }

        protected void anadirMenu(ToolStripMenuItem menu)
        {
            menuStrip1.Items.Add(menu);
        }
    }
}
