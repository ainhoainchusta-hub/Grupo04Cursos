using ILN;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Ventana principal específica para el rol Gestor, que amplía los menús comunes de <see cref="FPrincipal"/> con la gestión completa de alumnos, cursos y profesores.
    /// </summary>
    public partial class FGestor : FPrincipal
    {
        private ILNG lng
        {
            get { return (ILNG)ln; }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FGestor"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles base del formulario quedan inicializados.</post>
        public FGestor()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa la interfaz principal del gestor autenticado y construye las opciones específicas de sus menús desplegables.
        /// </summary>
        /// <param name="ln">Interfaz de lógica de negocio específica del gestor (<see cref="ILNG"/>).</param>
        /// <pre>El parámetro ln no debe ser null y debe corresponder a una sesión de gestor autenticada.</pre>
        /// <post>Configura la ventana heredada con el nombre del gestor y añade todas las operaciones de Alumnos, Cursos y Profesores.</post>
        public FGestor(ILNG ln) : base(ln)
        {
            configurarMenuGestor();
        }

        private void configurarMenuGestor()
        {
            // --- Menú Alumnos ---
            anadirOpcionAlumno("Dar de alta alumno", AltaAlumno_Click);
            anadirOpcionAlumno("Modificar alumno", ModificarAlumno_Click);
            anadirOpcionAlumno("Dar de baja alumno", BajaAlumno_Click);
            anadirOpcionAlumno("Búsqueda por DNI (Desplegable)", BusquedaAlumnoDni_Click);
            anadirOpcionAlumno("Obtener todos los alumnos (Ordenado)", ObtenerTodosAlumnos_Click);
            anadirOpcionAlumno("Recorrido uno a uno de alumnos", RecorridoAlumnos_Click);
            anadirOpcionAlumno("Desmatricular alumno", DesmatricularAlumno_Click);

            // --- Menú Cursos ---
            anadirOpcionCursos("Dar de alta curso", AltaCurso_Click);
            anadirOpcionCursos("Dar de baja curso", BajaCurso_Click);
            anadirOpcionCursos("Listado ordenado de cursos", ListadoOrdenadoCursos_Click);
            anadirOpcionCursos("Listado de cursos con capítulos", ListadoCursosCapitulos_Click);
            anadirOpcionCursos("Listado de cursos con alumnos", ListadoCursosAlumnos_Click);
            anadirOpcionCursos("Alumnos matriculados en un curso", AlumnosDeUnCurso_Click);
            anadirOpcionCursos("Filtrar cursos (Delegado)", FiltrarCursos_Click);
            anadirOpcionCursos("Habilitar curso", HabilitarCurso_Click);
            anadirOpcionCursos("Deshabilitar curso", DeshabilitarCurso_Click);
            anadirOpcionCursos("Calcular rentabilidad del curso", RentabilidadCurso_Click);

            // --- Menú Profesores ---
            ToolStripMenuItem profesores = new ToolStripMenuItem("Profesores");
            profesores.DropDownItems.Add(new ToolStripMenuItem("Dar de alta profesor", null, AltaProfesor_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Modificar profesor", null, ModificarProfesor_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Dar de baja profesor", null, BajaProfesor_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Consultar profesor (Clave)", null, BusquedaProfesorClave_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Búsqueda de profesor (Desplegable)", null, BusquedaProfesorCombo_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Obtener todos los profesores (Ordenado)", null, ListadoOrdenadoProfesores_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Recorrido uno a uno de profesores", null, RecorridoProfesores_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Consultar cursos de profesor", null, GestionDocenteProfesor_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Asignar profesor a curso", null, GestionDocenteProfesor_Click));
            profesores.DropDownItems.Add(new ToolStripMenuItem("Quitar profesor de curso", null, GestionDocenteProfesor_Click));

            anadirMenu(profesores);
        }

        // ==========================================
        // PARTE 1: ALUMNOS
        // ==========================================

        private void AltaAlumno_Click(object sender, EventArgs e)
        {
            bool repetir;
            do
            {
                repetir = false;
                using (FClave fClave = new FClave("Alta de alumno", "Código alumno:"))
                {
                    if (fClave.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            if (lng.consultarAlumno(fClave.Clave) != null)
                            {
                                DialogResult resp = MessageBox.Show(
                                    "¿Quieres introducir otro?",
                                    "Ya existe un alumno con ese código",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
                                repetir = (resp == DialogResult.Yes);
                            }
                            else
                            {
                                using (FAlumno fAlumno = new FAlumno(fClave.Clave))
                                {
                                    if (fAlumno.ShowDialog() == DialogResult.OK)
                                    {
                                        MD.Alumno nuevo = fAlumno.AlumnoDatos;
                                        lng.darAltaAlumno(nuevo.CodigoAlumno, nuevo.Nombre, nuevo.Dni);
                                        MessageBox.Show("Alumno dado de alta correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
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

        private void BajaAlumno_Click(object sender, EventArgs e)
        {
            bool repetir;
            do
            {
                repetir = false;
                using (FClave fClave = new FClave("Baja de alumno", "Código alumno:"))
                {
                    if (fClave.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            MD.Alumno alumno = lng.consultarAlumno(fClave.Clave);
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
                                using (FAlumno fAlumno = new FAlumno(alumno, true))
                                {
                                    if (fAlumno.ShowDialog() == DialogResult.OK)
                                    {
                                        DialogResult confirmar = MessageBox.Show(
                                            "¿Está seguro que desea dar de baja al alumno?",
                                            "Aviso",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

                                        if (confirmar == DialogResult.Yes)
                                        {
                                            lng.darBajaAlumno(alumno.CodigoAlumno);
                                            MessageBox.Show("Alumno eliminado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                    }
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

        private void BusquedaAlumnoDni_Click(object sender, EventArgs e)
        {
            var alumnos = lng.obtenerTodosLosAlumnos();
            if (alumnos.Count == 0)
            {
                MessageBox.Show("No hay alumnos registrados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FSeleccionCombo fCombo = new FSeleccionCombo(
                "Búsqueda de alumno por DNI",
                "DNI:",
                "Nombre:",
                alumnos.Cast<object>(),
                "Dni",
                obj => $"{((MD.Alumno)obj).Nombre} (Cód: {((MD.Alumno)obj).CodigoAlumno})"))
            {
                fCombo.ShowDialog();
            }
        }

        private void ObtenerTodosAlumnos_Click(object sender, EventArgs e)
        {
            var alumnos = lng.obtenerTodosLosAlumnos();
            using (FListadoOrdenadoAlumnos fListado = new FListadoOrdenadoAlumnos(alumnos))
            {
                fListado.ShowDialog();
            }
        }

        private void RecorridoAlumnos_Click(object sender, EventArgs e)
        {
            var alumnos = lng.obtenerTodosLosAlumnos();
            if (alumnos.Count == 0)
            {
                MessageBox.Show("No hay alumnos registrados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FRecorridoAlumnos fRecorrido = new FRecorridoAlumnos(alumnos))
            {
                fRecorrido.ShowDialog();
            }
        }

        private void DesmatricularAlumno_Click(object sender, EventArgs e)
        {
            var cursos = lng.obtenerCursos();
            var alumnos = lng.obtenerTodosLosAlumnos();

            if (cursos.Count == 0 || alumnos.Count == 0)
            {
                MessageBox.Show(
                    "Debe haber cursos y alumnos registrados.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (FMatricula fMat =
                new FMatricula("Desmatricular alumno de curso", cursos, alumnos))
            {
                if (fMat.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        lng.desmatricularAlumno(
                            fMat.AlumnoSeleccionado.CodigoAlumno,
                            fMat.CursoSeleccionado.Codigo);

                        MessageBox.Show(
                            "Alumno desmatriculado correctamente.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ==========================================
        // PARTE 2: PROFESORES
        // ==========================================

        private void AltaProfesor_Click(object sender, EventArgs e)
        {
            bool repetir;
            do
            {
                repetir = false;
                using (FClave fClave = new FClave("Alta de profesor", "Login del profesor:"))
                {
                    if (fClave.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            if (lng.consultarProfesor(fClave.Clave) != null)
                            {
                                DialogResult resp = MessageBox.Show(
                                    "¿Quieres introducir otro?",
                                    "Ya existe un profesor con ese login",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
                                repetir = (resp == DialogResult.Yes);
                            }
                            else
                            {
                                using (FDatosProfesor fProf = new FDatosProfesor(fClave.Clave))
                                {
                                    if (fProf.ShowDialog() == DialogResult.OK)
                                    {
                                        lng.darAltaProfesor(
                                            fProf.Login,
                                            fProf.Contrasena,
                                            fProf.NombreProfesor,
                                            fProf.Nss,
                                            fProf.Especialidad);
                                        MessageBox.Show("Profesor dado de alta correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    }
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

        private void BajaProfesor_Click(object sender, EventArgs e)
        {
            bool repetir;
            do
            {
                repetir = false;
                using (FClave fClave = new FClave("Baja de profesor", "Login del profesor:"))
                {
                    if (fClave.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            MD.Profesor prof = lng.consultarProfesor(fClave.Clave);
                            if (prof == null)
                            {
                                DialogResult resp = MessageBox.Show(
                                    "¿Quieres introducir otro?",
                                    "No existe un profesor con ese login",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
                                repetir = (resp == DialogResult.Yes);
                            }
                            else
                            {
                                using (FDatosProfesor fProf = new FDatosProfesor(prof, true))
                                {
                                    if (fProf.ShowDialog() == DialogResult.OK)
                                    {
                                        if (MessageBox.Show("¿Está seguro que desea dar de baja al profesor?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                        {
                                            lng.darBajaProfesor(prof.Login);
                                            MessageBox.Show("Profesor eliminado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        }
                                    }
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

        private void BusquedaProfesorClave_Click(object sender, EventArgs e)
        {
            bool repetir;
            do
            {
                repetir = false;
                using (FClave fClave = new FClave("Consultar profesor", "Login del profesor:"))
                {
                    if (fClave.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            MD.Profesor prof = lng.consultarProfesor(fClave.Clave);
                            if (prof == null)
                            {
                                DialogResult resp = MessageBox.Show(
                                    "¿Quieres introducir otro?",
                                    "No existe un profesor con ese login",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);
                                repetir = (resp == DialogResult.Yes);
                            }
                            else
                            {
                                using (FDatosProfesor fProf = new FDatosProfesor(prof, false))
                                {
                                    fProf.ShowDialog();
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

        private void BusquedaProfesorCombo_Click(object sender, EventArgs e)
        {
            var profesores = lng.obtenerTodosLosProfesores();
            if (profesores.Count == 0)
            {
                MessageBox.Show("No hay profesores registrados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FSeleccionCombo fCombo = new FSeleccionCombo(
                "Búsqueda de profesor",
                "Login:",
                "Nombre y especialidad:",
                profesores.Cast<object>(),
                "Login",
                obj => $"{((MD.Profesor)obj).Nombre} ({((MD.Profesor)obj).Especialidad})"))
            {
                fCombo.ShowDialog();
            }
        }

        private void ListadoOrdenadoProfesores_Click(object sender, EventArgs e)
        {
            var profesores = lng.obtenerTodosLosProfesores();
            using (FListadoOrdenadoProfesores fListado = new FListadoOrdenadoProfesores(profesores))
            {
                fListado.ShowDialog();
            }
        }

        private void RecorridoProfesores_Click(object sender, EventArgs e)
        {
            var profesores = lng.obtenerTodosLosProfesores();
            if (profesores.Count == 0)
            {
                MessageBox.Show("No hay profesores registrados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FRecorridoProfesores fRecorrido = new FRecorridoProfesores(profesores))
            {
                fRecorrido.ShowDialog();
            }
        }

        private void GestionDocenteProfesor_Click(object sender, EventArgs e)
        {
            using (FAsignarProfesorCurso fAsig = new FAsignarProfesorCurso(lng))
            {
                fAsig.ShowDialog();
            }
        }

        // ==========================================
        // PARTE 3: CURSOS
        // ==========================================

        private void AltaCurso_Click(object sender, EventArgs e)
        {
            var profesores = lng.obtenerTodosLosProfesores();

            if (profesores.Count == 0)
            {
                MessageBox.Show(
                    "Debe dar de alta al menos un profesor antes de crear un curso.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool repetir;

            do
            {
                repetir = false;

                using (FClave fClave =
                    new FClave("Alta de curso", "Código del curso:"))
                {
                    if (fClave.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            if (lng.consultarCurso(fClave.Clave) != null)
                            {
                                DialogResult resp = MessageBox.Show(
                                    "¿Quieres introducir otro?",
                                    "Ya existe un curso con ese código",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question);

                                repetir = (resp == DialogResult.Yes);
                            }
                            else
                            {
                                using (FCurso fCurso =
                                    new FCurso(fClave.Clave, profesores))
                                {
                                    if (fCurso.ShowDialog() == DialogResult.OK)
                                    {
                                        MD.Curso datos = fCurso.CursoDatos;
                                        var profs = fCurso.ProfesoresSeleccionados;

                                        lng.darAltaCurso(
                                            datos.Codigo,
                                            datos.Titulo,
                                            datos.NumeroHoras,
                                            datos.Precio,
                                            profs[0].Login);

                                        for (int i = 1; i < profs.Count; i++)
                                        {
                                            lng.asignarProfesorACurso(
                                                profs[i].Login,
                                                datos.Codigo);
                                        }

                                        bool estadoActual = lng.obtenerEstadoCurso(datos.Codigo);
                                        if (fCurso.HabilitadoSeleccionado && !estadoActual)
                                            lng.habilitarCurso(datos.Codigo);
                                        else if (!fCurso.HabilitadoSeleccionado && estadoActual)
                                            lng.deshabilitarCurso(datos.Codigo);

                                        MessageBox.Show(
                                            "Curso dado de alta correctamente.",
                                            "Aviso",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Information);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }

            } while (repetir);
        }

        private void BajaCurso_Click(object sender, EventArgs e)
        {
            using (FClave fClave =
                new FClave("Baja de curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MD.Curso curso = lng.consultarCurso(fClave.Clave);

                        if (curso == null)
                        {
                            MessageBox.Show(
                                "No existe ningún curso con ese código.",
                                "Información",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            return;
                        }

                        using (FCurso fCurso = new FCurso(curso, true))
                        {
                            if (fCurso.ShowDialog() == DialogResult.OK)
                            {
                                if (MessageBox.Show(
                                    "¿Está seguro que desea dar de baja el curso?",
                                    "Aviso",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question) == DialogResult.Yes)
                                {
                                    lng.darBajaCurso(curso.Codigo);

                                    MessageBox.Show(
                                        "Curso eliminado.",
                                        "Aviso",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ListadoOrdenadoCursos_Click(object sender, EventArgs e)
        {
            using (FMaestroDetalleCursos f = new FMaestroDetalleCursos(lng.obtenerCursos(), "Listado ordenado de cursos"))
            {
                f.ShowDialog();
            }
        }

        private void ListadoCursosCapitulos_Click(object sender, EventArgs e)
        {
            using (FMaestroDetalleCursos f = new FMaestroDetalleCursos(lng.obtenerCursos(), "Listado de cursos con información sobre capítulos", "Capitulos"))
            {
                f.ShowDialog();
            }
        }

        private void ListadoCursosAlumnos_Click(object sender, EventArgs e)
        {
            using (FMaestroDetalleCursos f = new FMaestroDetalleCursos(lng.obtenerCursos(), "Listado de cursos con alumnos matriculados", "Alumnos"))
            {
                f.ShowDialog();
            }
        }

        private void AlumnosDeUnCurso_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Alumnos de un curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MD.Curso c = lng.consultarCurso(fClave.Clave);
                        if (c == null)
                        {
                            MessageBox.Show("No existe ningún curso con ese código.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        using (FListadoOrdenadoAlumnos fList = new FListadoOrdenadoAlumnos(c.Alumnos, $"Alumnos de {c.Titulo}"))
                        {
                            fList.ShowDialog();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void FiltrarCursos_Click(object sender, EventArgs e)
        {
            using (FFiltrarCursos fFiltro = new FFiltrarCursos())
            {
                if (fFiltro.ShowDialog() == DialogResult.OK)
                {
                    var filtrados = lng.filtrarCursos(fFiltro.Criterio);
                    using (FMaestroDetalleCursos fRes = new FMaestroDetalleCursos(filtrados, "Cursos filtrados"))
                    {
                        fRes.ShowDialog();
                    }
                }
            }
        }

        private void HabilitarCurso_Click(object sender, EventArgs e)
        {
            using (FClave fClave =
                new FClave("Habilitar curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        lng.habilitarCurso(fClave.Clave);

                        MessageBox.Show(
                            "Curso habilitado correctamente.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DeshabilitarCurso_Click(object sender, EventArgs e)
        {
            using (FClave fClave =
                new FClave("Deshabilitar curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        lng.deshabilitarCurso(fClave.Clave);

                        MessageBox.Show(
                            "Curso deshabilitado correctamente.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void RentabilidadCurso_Click(object sender, EventArgs e)
        {
            using (FClave fClave =
                new FClave("Rentabilidad del curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        double rent =
                            lng.calcularRentabilidadCurso(fClave.Clave);

                        MessageBox.Show(
                            $"La rentabilidad económica del curso '{fClave.Clave}' es: {rent:F2} €",
                            "Rentabilidad",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ModificarAlumno_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Modificar alumno", "Código del alumno:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MD.Alumno alumno = lng.consultarAlumno(fClave.Clave);
                        if (alumno == null)
                        {
                            MessageBox.Show("No existe ningún alumno con ese código.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        using (FAlumno fAlumno = new FAlumno(alumno, false, true))
                        {
                            if (fAlumno.ShowDialog() == DialogResult.OK)
                            {
                                lng.modificarAlumno(alumno.CodigoAlumno, fAlumno.NombreAlumno);
                                MessageBox.Show("Alumno modificado correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ModificarProfesor_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Modificar profesor", "Login del profesor:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MD.Profesor prof = lng.consultarProfesor(fClave.Clave);
                        if (prof == null)
                        {
                            MessageBox.Show("No existe ningún profesor con ese login.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        using (FDatosProfesor fProf = new FDatosProfesor(prof, false, true))
                        {
                            if (fProf.ShowDialog() == DialogResult.OK)
                            {
                                lng.modificarProfesor(prof.Login, fProf.NombreProfesor, fProf.Especialidad);
                                MessageBox.Show("Profesor modificado correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void FGestor_Load(object sender, EventArgs e)
        {

        }
    }
}
