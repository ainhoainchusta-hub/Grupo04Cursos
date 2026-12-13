using ILN;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Ventana principal específica para el rol Profesor, que amplía los menús comunes de <see cref="FPrincipal"/> con la gestión de sus capítulos, materiales didácticos y consulta de datos personales.
    /// </summary>
    public partial class FProfesor : FPrincipal
    {
        private ILNP lnp
        {
            get { return (ILNP)ln; }
        }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FProfesor"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles base del formulario quedan inicializados.</post>
        public FProfesor()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa la interfaz principal del profesor autenticado y construye las opciones específicas de sus menús desplegables.
        /// </summary>
        /// <param name="ln">Interfaz de lógica de negocio específica del profesor (<see cref="ILNP"/>).</param>
        /// <pre>El parámetro ln no debe ser null y debe corresponder a una sesión de profesor autenticada.</pre>
        /// <post>Configura la ventana heredada con el nombre del profesor y añade sus opciones de Alumnos, Cursos y Profesor.</post>
        public FProfesor(ILNP ln) : base(ln)
        {
            configurarMenuProfesor();
        }

        private void configurarMenuProfesor()
        {
            // --- Menú Alumnos ---
            anadirOpcionAlumno("Búsqueda por DNI (Desplegable)", BusquedaAlumnoDni_Click);
            anadirOpcionAlumno("Listado de alumnos de un curso", AlumnosDeUnCurso_Click);

            // --- Menú Cursos ---
            anadirOpcionCursos("Listado de mis cursos con capítulos", ListadoCursosCapitulos_Click);
            anadirOpcionCursos("Listado de mis cursos con alumnos", ListadoCursosAlumnos_Click);
            anadirOpcionCursos("Filtrar mis cursos (Delegado)", FiltrarCursos_Click);

            // --- Menú Profesor (Capítulos, Materiales y Ficha Personal) ---
            ToolStripMenuItem profesor = new ToolStripMenuItem("Profesor");
            profesor.DropDownItems.Add(new ToolStripMenuItem("Obtener mi información", null, MiInformacion_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Crear capítulo", null, CrearCapitulo_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Modificar capítulo", null, ModificarCapitulo_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Eliminar capítulo", null, EliminarCapitulo_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Consultar capítulos", null, ConsultarCapitulos_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Añadir material", null, AnadirMaterial_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Modificar material", null, ModificarMaterial_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Cambiar disponibilidad del material", null, CambiarDisponibilidadMaterial_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Eliminar material", null, EliminarMaterial_Click));
            profesor.DropDownItems.Add(new ToolStripMenuItem("Consultar materiales de capítulo", null, ConsultarMaterialesCapitulo_Click));

            anadirMenu(profesor);
        }

        // ==========================================
        // PARTE 1: ALUMNOS
        // ==========================================

        private void BusquedaAlumnoDni_Click(object sender, EventArgs e)
        {
            var alumnos = lnp.obtenerCursos()
                             .SelectMany(c => c.Alumnos)
                             .GroupBy(a => a.CodigoAlumno)
                             .Select(g => g.First())
                             .ToList();

            if (alumnos.Count == 0)
            {
                MessageBox.Show("No tienes alumnos matriculados en tus cursos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void AlumnosDeUnCurso_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Alumnos de un curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MD.Curso c = lnp.consultarCurso(fClave.Clave);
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

        // ==========================================
        // PARTE 2: MI INFORMACIÓN
        // ==========================================

        private void MiInformacion_Click(object sender, EventArgs e)
        {
            try
            {
                MD.Profesor yo = lnp.obtenerMiInformacion();
                using (FDatosProfesor fDatos = new FDatosProfesor(yo, false))
                {
                    fDatos.Text = "Mi información personal";
                    fDatos.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // PARTE 3: CURSOS, CAPÍTULOS Y MATERIALES
        // ==========================================

        private void ListadoCursosCapitulos_Click(object sender, EventArgs e)
        {
            using (FMaestroDetalleCursos f = new FMaestroDetalleCursos(lnp.obtenerCursos(), "Mis cursos con capítulos", "Capitulos"))
            {
                f.ShowDialog();
            }
        }

        private void ListadoCursosAlumnos_Click(object sender, EventArgs e)
        {
            using (FMaestroDetalleCursos f = new FMaestroDetalleCursos(lnp.obtenerCursos(), "Mis cursos con alumnos", "Alumnos"))
            {
                f.ShowDialog();
            }
        }

        private void FiltrarCursos_Click(object sender, EventArgs e)
        {
            using (FFiltrarCursos fFiltro = new FFiltrarCursos())
            {
                if (fFiltro.ShowDialog() == DialogResult.OK)
                {
                    var filtrados = lnp.filtrarCursos(fFiltro.Criterio);
                    using (FMaestroDetalleCursos fRes = new FMaestroDetalleCursos(filtrados, "Mis cursos filtrados"))
                    {
                        fRes.ShowDialog();
                    }
                }
            }
        }

        private void CrearCapitulo_Click(object sender, EventArgs e)
        {
            using (FClave fClave = new FClave("Añadir capítulo a curso", "Código del curso:"))
            {
                if (fClave.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MD.Curso curso = lnp.consultarCurso(fClave.Clave);
                        if (curso == null)
                        {
                            MessageBox.Show("No existe ningún curso con ese código.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        using (FConfigurarCapitulo fCap = new FConfigurarCapitulo(curso.Codigo))
                        {
                            if (fCap.ShowDialog() == DialogResult.OK)
                            {
                                lnp.crearCapitulo(curso.Codigo, fCap.NumeroCapitulo, fCap.TituloCapitulo);
                                foreach (MD.Material m in fCap.MaterialesNuevos)
                                    lnp.anadirMaterial(curso.Codigo, fCap.NumeroCapitulo, m.Descripcion, m.Disponible, m.NombreArchivo, m.Formato);

                                MessageBox.Show("Capítulo añadido correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void ModificarCapitulo_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Modificar capítulo (1/2)", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fNum = new FClave("Modificar capítulo (2/2)", "Número de capítulo:"))
                {
                    if (fNum.ShowDialog() != DialogResult.OK) return;
                    if (!int.TryParse(fNum.Clave, out int numCap))
                    {
                        MessageBox.Show("El número de capítulo debe ser entero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        var caps = lnp.consultarCapitulos(fCurso.Clave);
                        MD.Capitulo cap = caps.FirstOrDefault(c => c.Numero == numCap);
                        if (cap == null)
                        {
                            MessageBox.Show("No existe ese capítulo en el curso.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        using (FConfigurarCapitulo fConfig = new FConfigurarCapitulo(fCurso.Clave, cap))
                        {
                            if (fConfig.ShowDialog() == DialogResult.OK)
                            {
                                lnp.modificarCapitulo(fCurso.Clave, numCap, fConfig.TituloCapitulo);
                                foreach (MD.Material m in fConfig.MaterialesNuevos)
                                    lnp.anadirMaterial(fCurso.Clave, numCap, m.Descripcion, m.Disponible, m.NombreArchivo, m.Formato);

                                MessageBox.Show("Capítulo actualizado correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void EliminarCapitulo_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Eliminar capítulo (1/2)", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fNum = new FClave("Eliminar capítulo (2/2)", "Número de capítulo:"))
                {
                    if (fNum.ShowDialog() != DialogResult.OK) return;
                    if (!int.TryParse(fNum.Clave, out int numCap)) return;

                    try
                    {
                        if (MessageBox.Show($"¿Eliminar el capítulo {numCap} y todos sus materiales?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            lnp.eliminarCapitulo(fCurso.Clave, numCap);
                            MessageBox.Show("Capítulo eliminado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ConsultarCapitulos_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Consultar capítulos", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var caps = lnp.consultarCapitulos(fCurso.Clave);
                    if (caps.Count == 0)
                    {
                        MessageBox.Show("El curso no tiene capítulos registrados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string texto = string.Join(Environment.NewLine, caps.Select(c =>
                            $"Capítulo {c.Numero}: {c.Titulo} ({c.Materiales.Count} materiales)"));
                        MessageBox.Show(texto, $"Capítulos del curso {fCurso.Clave}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AnadirMaterial_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Añadir material (1/2)", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fNum = new FClave("Añadir material (2/2)", "Número de capítulo:"))
                {
                    if (fNum.ShowDialog() != DialogResult.OK) return;
                    if (!int.TryParse(fNum.Clave, out int numCap)) return;

                    using (FAnadirMaterial fMat = new FAnadirMaterial(fCurso.Clave, numCap))
                    {
                        if (fMat.ShowDialog() == DialogResult.OK)
                        {
                            try
                            {
                                lnp.anadirMaterial(fCurso.Clave, numCap, fMat.Descripcion, fMat.Disponible, fMat.NombreArchivo, fMat.Formato);
                                MessageBox.Show("Material añadido correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void ModificarMaterial_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Modificar material (1/3)", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fNum = new FClave("Modificar material (2/3)", "Número de capítulo:"))
                {
                    if (fNum.ShowDialog() != DialogResult.OK) return;
                    if (!int.TryParse(fNum.Clave, out int numCap)) return;

                    using (FClave fArch = new FClave("Modificar material (3/3)", "Nombre del archivo:"))
                    {
                        if (fArch.ShowDialog() != DialogResult.OK) return;
                        try
                        {
                            var mats = lnp.consultarMaterialesDeCapitulo(fCurso.Clave, numCap);
                            MD.Material mat = mats.FirstOrDefault(m => m.NombreArchivo.Equals(fArch.Clave, StringComparison.OrdinalIgnoreCase));
                            if (mat == null)
                            {
                                MessageBox.Show("No existe ese archivo en el capítulo.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            using (FAnadirMaterial fMod = new FAnadirMaterial(fCurso.Clave, numCap, mat))
                            {
                                if (fMod.ShowDialog() == DialogResult.OK)
                                {
                                    lnp.modificarMaterial(fCurso.Clave, numCap, mat.NombreArchivo, fMod.Descripcion, fMod.Disponible);
                                    MessageBox.Show("Material modificado correctamente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        }

        private void CambiarDisponibilidadMaterial_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Disponibilidad material (1/3)", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fNum = new FClave("Disponibilidad material (2/3)", "Número de capítulo:"))
                {
                    if (fNum.ShowDialog() != DialogResult.OK) return;
                    if (!int.TryParse(fNum.Clave, out int numCap)) return;
                    using (FClave fArch = new FClave("Disponibilidad material (3/3)", "Nombre del archivo:"))
                    {
                        if (fArch.ShowDialog() != DialogResult.OK) return;
                        DialogResult disp = MessageBox.Show("¿Desea que el material esté DISPONIBLE para los alumnos?", "Disponibilidad", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        if (disp == DialogResult.Cancel) return;

                        try
                        {
                            lnp.cambiarDisponibilidadMaterial(fCurso.Clave, numCap, fArch.Clave, disp == DialogResult.Yes);
                            MessageBox.Show("Disponibilidad actualizada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void EliminarMaterial_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Eliminar material (1/3)", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fNum = new FClave("Eliminar material (2/3)", "Número de capítulo:"))
                {
                    if (fNum.ShowDialog() != DialogResult.OK) return;
                    if (!int.TryParse(fNum.Clave, out int numCap)) return;
                    using (FClave fArch = new FClave("Eliminar material (3/3)", "Nombre del archivo:"))
                    {
                        if (fArch.ShowDialog() != DialogResult.OK) return;
                        try
                        {
                            if (MessageBox.Show($"¿Eliminar el material '{fArch.Clave}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                lnp.eliminarMaterial(fCurso.Clave, numCap, fArch.Clave);
                                MessageBox.Show("Material eliminado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void ConsultarMaterialesCapitulo_Click(object sender, EventArgs e)
        {
            using (FClave fCurso = new FClave("Materiales de capítulo (1/2)", "Código del curso:"))
            {
                if (fCurso.ShowDialog() != DialogResult.OK) return;
                using (FClave fNum = new FClave("Materiales de capítulo (2/2)", "Número de capítulo:"))
                {
                    if (fNum.ShowDialog() != DialogResult.OK) return;
                    if (!int.TryParse(fNum.Clave, out int numCap)) return;

                    try
                    {
                        var mats = lnp.consultarMaterialesDeCapitulo(fCurso.Clave, numCap);
                        if (mats.Count == 0)
                            MessageBox.Show("El capítulo no tiene materiales.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                        {
                            string info = string.Join(Environment.NewLine, mats.Select(m =>
                                $"{m.NombreArchivo} [{m.Formato}] - {(m.Disponible ? "Disponible" : "Oculto")} - {m.Descripcion}"));
                            MessageBox.Show(info, $"Materiales Cap. {numCap}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void FProfesor_Load(object sender, EventArgs e)
        {

        }
    }
}
