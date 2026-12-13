using ILN;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario principal base que implementa las operaciones comunes a todos los empleados y la estructura de menús extensible por herencia.
    /// </summary>
    public partial class FPrincipal : Form
    {
        /// <summary>
        /// Referencia protegida a la interfaz de lógica de negocio común (<see cref="ILNE"/>) accesible por los formularios derivados.
        /// </summary>
        protected ILNE ln;

        /// <summary>
        /// Indica si el cierre de la ventana fue provocado por una solicitud de cambio de usuario en lugar del cierre definitivo de la aplicación.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Devuelve true si el usuario pulsó Cambio de usuario; false en caso contrario.</post>
        public bool CambioUsuarioSolicitado
        {
            get;
            private set;
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FPrincipal"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>La barra de menús común queda inicializada.</post>
        public FPrincipal()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa la ventana principal asociando la lógica de negocio y mostrando el nombre del empleado autenticado en el título.
        /// </summary>
        /// <param name="ln">Instancia de la lógica de negocio general (<see cref="ILNE"/>).</param>
        /// <pre>El parámetro ln no debe ser null.</pre>
        /// <post>La ventana queda vinculada a la sesión activa y actualiza su barra de título si hay un empleado autenticado.</post>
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

        /// <summary>
        /// Añade dinámicamente una nueva opción al desplegable del menú Alumnos desde los formularios derivados.
        /// </summary>
        /// <param name="nombre">Texto visible de la opción de menú.</param>
        /// <param name="manejador">Controlador de evento que se ejecutará al hacer clic en la opción.</param>
        /// <pre>Los parámetros nombre y manejador no deben ser null.</pre>
        /// <post>La nueva entrada queda incorporada al final del menú Alumnos.</post>
        protected void anadirOpcionAlumno(string nombre, EventHandler manejador)
        {
            alumnoToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem(nombre, null, manejador));
        }

        /// <summary>
        /// Añade dinámicamente una nueva opción al desplegable del menú Cursos desde los formularios derivados.
        /// </summary>
        /// <param name="nombre">Texto visible de la opción de menú.</param>
        /// <param name="manejador">Controlador de evento que se ejecutará al hacer clic en la opción.</param>
        /// <pre>Los parámetros nombre y manejador no deben ser null.</pre>
        /// <post>La nueva entrada queda incorporada al final del menú Cursos.</post>
        protected void anadirOpcionCursos(string nombre, EventHandler manejador)
        {
            cursosToolStripMenuItem.DropDownItems.Add(
                new ToolStripMenuItem(nombre, null, manejador));
        }

        /// <summary>
        /// Incorpora un menú desplegable completo de nivel superior a la barra de menús principal.
        /// </summary>
        /// <param name="menu">Elemento de menú de nivel superior que se añadirá a <c>menuStrip1</c>.</param>
        /// <pre>El parámetro menu no debe ser null.</pre>
        /// <post>El nuevo menú queda visible en la barra principal de la ventana.</post>
        protected void anadirMenu(ToolStripMenuItem menu)
        {
            menuStrip1.Items.Add(menu);
        }
    }
}
