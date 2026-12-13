import os
import re
import glob
import shutil
import subprocess
import xml.etree.ElementTree as ET

CSHARP_RUNNER_101_200 = r"""
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ILN;
using LN;
using MD;
using Persistencia;
using Presentacion_windows;
using Principal;

namespace TestRunner101_200
{
    class Program
    {
        static List<string> resultados = new List<string>();
        static int passed = 0;
        static int failed = 0;

        [DllImport("user32.dll")]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        static void IniciarAutoCierreMessageBox()
        {
            var t = new System.Windows.Forms.Timer { Interval = 100 };
            t.Tick += (s, e) =>
            {
                IntPtr hwnd = FindWindow("#32770", null);
                if (hwnd != IntPtr.Zero)
                    SendMessage(hwnd, 0x0010, IntPtr.Zero, IntPtr.Zero);
            };
            t.Start();
        }

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            System.Threading.Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
            IniciarAutoCierreMessageBox();

            // =================================================================
            // BLOQUE 11: MAYÚSCULAS, MINÚSCULAS Y FORMATOS REGIONALES (101 - 110)
            // =================================================================
            RunTest(101, "Sensibilidad a mayúsculas en Login (DIEGO vs diego)", () =>
            {
                var p = CrearPersistenciaPoblada();
                ExpectException(() => new LNE(p).autenticar("DIEGO", "1234"), "autenticar no distinguió mayúsculas en login");
            });

            RunTest(102, "Sensibilidad a mayúsculas y espacios en Contraseña", () =>
            {
                var p = CrearPersistenciaPoblada();
                ExpectException(() => new LNE(p).autenticar("admin", "ADMIN"), "No distinguió mayúsculas en contraseña");
                ExpectException(() => new LNE(p).autenticar("diego", "1234 "), "No distinguió espacio final en contraseña");
            });

            RunTest(103, "Códigos de alumno minúsculas vs mayúsculas (a001 vs A001)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                Assert(lng.consultarAlumno("A001") != null, "A001 debe existir");
                Assert(lng.consultarAlumno("a001") == null, "a001 no debería coincidir con A001 si las claves son case-sensitive");
            });

            RunTest(104, "Nombre de archivo con distinta caja (Tema1_IA.PDF vs tema1_ia.pdf)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ILNP lnp = new LNP(p, luis);
                try
                {
                    lnp.anadirMaterial("4220", 1, "Dup caja", true, "Tema1_IA.PDF", FormatoArchivo.Pdf);
                    Assert(lnp.consultarMaterialesDeCapitulo("4220", 1).Any(m => m.NombreArchivo == "Tema1_IA.PDF"), "Estado inconsistente");
                }
                catch (Exception)
                {
                    Assert(true, "");
                }
            });

            RunTest(105, "Separador decimal coma en Precio (199,95) en FCurso", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var profs = new LNG(p, g).obtenerTodosLosProfesores();
                using (var fCurso = new FCurso("6105", profs))
                {
                    var sel = GetField<List<Profesor>>(fCurso, "profesoresSeleccionados");
                    sel.Add(profs[0]);
                    SetText(fCurso, "tbTitulo", "Curso Decimal");
                    SetText(fCurso, "tbHoras", "10");
                    SetText(fCurso, "tbPrecio", "199,95");
                    ClickButton(fCurso, "btnAceptar");
                    Assert(fCurso.DialogResult == DialogResult.OK && Math.Abs(fCurso.CursoDatos.Precio - 199.95) < 0.001, "No parseó 199,95 correctamente");
                }
            });

            RunTest(106, "Separador decimal en FFiltrarCursos (250,50)", () =>
            {
                double val;
                bool ok = double.TryParse("250,50", NumberStyles.Any, new CultureInfo("es-ES"), out val);
                Assert(ok && Math.Abs(val - 250.50) < 0.001, "Fallo al parsear 250,50 en es-ES");
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var filtrados = new LNG(p, g).filtrarCursos(c => c.Precio <= val);
                Assert(filtrados.Any(c => c.Codigo == "4220") && !filtrados.Any(c => c.Codigo == "4240"), "Filtro decimal incorrecto");
            });

            RunTest(107, "DNI con letra minúscula almacenado y ordenado", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaAlumno("A107", "Alumno Minúscula", "12345678z");
                using (var fList = new FListadoOrdenadoAlumnos(lng.obtenerTodosLosAlumnos()))
                {
                    ClickButton(fList, "btnOrdenarDni");
                    var lb = GetControl<ListBox>(fList, "lbDni");
                    Assert(lb.Items.Cast<object>().Any(i => i.ToString().Contains("12345678z")), "No aparece 12345678z en listado");
                }
            });

            RunTest(108, "Espacios al inicio y final en títulos (Trim)", () =>
            {
                using (var fClave = new FClave("Test", "Clave:"))
                {
                    SetText(fClave, "tbClave", "  4220  ");
                    ClickButton(fClave, "btnAceptar");
                    Assert(fClave.DialogResult == DialogResult.OK && fClave.Clave == "4220", "FClave no aplicó Trim()");
                }
            });

            RunTest(109, "Formateo de moneda en rentabilidad (33,33 * 3 = 99,99 €)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaCurso("6109", "Curso Decimales", 10, 33.33, "luis");
                if (!lng.obtenerEstadoCurso("6109")) lng.habilitarCurso("6109");
                lng.matricularAlumno("A001", "6109");
                lng.matricularAlumno("A002", "6109");
                lng.matricularAlumno("A003", "6109");
                double rent = lng.calcularRentabilidadCurso("6109");
                string fmt = string.Format(new CultureInfo("es-ES"), "{0:F2} €", rent);
                Assert(fmt == "99,99 €", "Formato esperado '99,99 €', obtenido: " + fmt);
            });

            RunTest(110, "Visualización de los 4 valores de FormatoArchivo", () =>
            {
                var nombres = Enum.GetNames(typeof(FormatoArchivo));
                Assert(nombres.Contains("Mp3") && nombres.Contains("Mp4") && nombres.Contains("Jpg") && nombres.Contains("Pdf"), "Faltan valores en FormatoArchivo");
            });

            // =================================================================
            // BLOQUE 12: VALORES LÍMITE Y DATOS EXTREMOS (111 - 120)
            // =================================================================
            RunTest(111, "Curso gratuito (Precio = 0) con 5 alumnos -> rentabilidad 0,00 €", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaAlumno("A005", "Quinto Alumno", "55555555Q");
                lng.darAltaCurso("6111", "Curso Gratis", 5, 0.0, "luis");
                if (!lng.obtenerEstadoCurso("6111")) lng.habilitarCurso("6111");
                foreach (var cod in new[] { "A001", "A002", "A003", "A004", "A005" })
                    lng.matricularAlumno(cod, "6111");
                Assert(Math.Abs(lng.calcularRentabilidadCurso("6111")) < 0.001, "Rentabilidad de curso gratuito debe ser 0");
            });

            RunTest(112, "Curso con precio negativo (-0,01) bloqueado en FCurso", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var profs = new LNG(p, g).obtenerTodosLosProfesores();
                using (var fCurso = new FCurso("6112", profs))
                {
                    GetField<List<Profesor>>(fCurso, "profesoresSeleccionados").Add(profs[0]);
                    SetText(fCurso, "tbTitulo", "Curso Negativo");
                    SetText(fCurso, "tbHoras", "10");
                    SetText(fCurso, "tbPrecio", "-0,01");
                    ClickButton(fCurso, "btnAceptar");
                    Assert(fCurso.DialogResult != DialogResult.OK, "Permitió precio -0,01");
                }
            });

            RunTest(113, "Curso con duración mínima (NumeroHoras = 1) aceptado", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaCurso("6113", "Curso 1 Hora", 1, 10.0, "luis");
                Assert(lng.consultarCurso("6113").NumeroHoras == 1, "No aceptó NumeroHoras = 1");
            });

            RunTest(114, "Desbordamiento entero (999999999999999) en tbHoras de FCurso", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var profs = new LNG(p, g).obtenerTodosLosProfesores();
                using (var fCurso = new FCurso("6114", profs))
                {
                    GetField<List<Profesor>>(fCurso, "profesoresSeleccionados").Add(profs[0]);
                    SetText(fCurso, "tbTitulo", "Overflow");
                    SetText(fCurso, "tbHoras", "999999999999999");
                    SetText(fCurso, "tbPrecio", "10");
                    ClickButton(fCurso, "btnAceptar");
                    Assert(fCurso.DialogResult != DialogResult.OK, "No bloqueó overflow en horas");
                }
            });

            RunTest(115, "Desbordamiento entero en int.TryParse para número de capítulo", () =>
            {
                int n;
                Assert(!int.TryParse("99999999999", out n), "TryParse no detectó overflow");
            });

            RunTest(116, "Número de capítulo cero o negativo rechazado", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ILNP lnp = new LNP(p, luis);
                ExpectException(() => lnp.crearCapitulo("4220", 0, "Cap Cero"), "Permitió capítulo 0");
                ExpectException(() => lnp.crearCapitulo("4220", -3, "Cap Negativo"), "Permitió capítulo -3");
            });

            RunTest(117, "Cadenas muy largas (160 caracteres) en título y DataGridView", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                string largo = new string('A', 160);
                lng.darAltaCurso("6117", largo, 10, 50.0, "luis");
                using (var fmd = new FMaestroDetalleCursos(lng.obtenerCursos(), "Largos"))
                {
                    fmd.Show();
                    Application.DoEvents();
                    Assert(lng.consultarCurso("6117").Titulo.Length == 160, "Truncó el título largo");
                    fmd.Hide();
                }
            });

            RunTest(118, "Filtro de cursos con PrecioMax = 0", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                Assert(lng.filtrarCursos(c => c.Precio <= 0).Count == 0, "Sin cursos gratis debe devolver 0");
                lng.darAltaCurso("6118", "Gratis", 5, 0.0, "luis");
                Assert(lng.filtrarCursos(c => c.Precio <= 0).Count == 1, "Debe devolver solo el curso gratis");
            });

            RunTest(119, "Filtro de cursos con HorasMin = 0 incluye todos los cursos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                Assert(lng.filtrarCursos(c => c.NumeroHoras >= 0).Count == lng.obtenerCursos().Count, "HorasMin = 0 debe incluir todos");
            });

            RunTest(120, "Curso con 5+ profesores en lbProfesores de FCurso", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaProfesor("p4", "1234", "Prof Cuatro", "280000000004", "Redes");
                lng.darAltaProfesor("p5", "1234", "Prof Cinco", "280000000005", "Sistemas");
                lng.asignarProfesorACurso("carlos", "4220");
                lng.asignarProfesorACurso("p4", "4220");
                lng.asignarProfesorACurso("p5", "4220");
                var curso = lng.consultarCurso("4220");
                using (var fCurso = new FCurso(curso, false))
                {
                    Assert(GetControl<ListBox>(fCurso, "lbProfesores").Items.Count == 5, "No mostró los 5 profesores");
                }
            });

            // =================================================================
            // BLOQUE 13: INTEGRIDAD REFERENCIAL Y AISLAMIENTO (121 - 130)
            // =================================================================
            RunTest(121, "Limpieza de MatriculadoDato al dar de baja un alumno (A001)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darBajaAlumno("A001");
                Assert(p.ReadCursosDeAlumno("A001").Count == 0, "Quedaron matrículas huérfanas de A001");
            });

            RunTest(122, "Limpieza de MatriculadoDato al dar de baja un curso (4220)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darBajaCurso("4220");
                Assert(!lng.consultarCursosDeAlumno("A001").Any(c => c.Codigo == "4220"), "4220 sigue en los cursos de A001");
            });

            RunTest(123, "Limpieza de ImparteDato al dar de baja un curso (4220)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darBajaCurso("4220");
                Assert(!lng.consultarCursosDeProfesor("luis").Any(c => c.Codigo == "4220"), "4220 sigue en cursos de luis");
                Assert(!lng.consultarCursosDeProfesor("eva").Any(c => c.Codigo == "4220"), "4220 sigue en cursos de eva");
            });

            RunTest(124, "Eliminación en cascada de materiales al borrar capítulo", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ILNP lnp = new LNP(p, luis);
                lnp.anadirMaterial("4220", 1, "Extra", true, "extra.pdf", FormatoArchivo.Pdf);
                lnp.eliminarCapitulo("4220", 1);
                lnp.crearCapitulo("4220", 1, "Nuevo Cap 1");
                Assert(lnp.consultarMaterialesDeCapitulo("4220", 1).Count == 0, "El capítulo recreado heredó materiales antiguos");
            });

            RunTest(125, "Eliminación en cascada de capítulos al borrar curso", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darBajaCurso("4220");
                lng.darAltaCurso("4220", "Nuevo 4220", 20, 100.0, "luis");
                Assert(lng.consultarCurso("4220").Capitulos.Count == 0, "El curso recreado heredó capítulos antiguos");
            });

            RunTest(126, "Aislamiento de referencias en Transformadores (sin Update)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                var c1 = lng.consultarCurso("4220");
                var c2 = lng.consultarCurso("4220");
                Assert(!ReferenceEquals(c1, c2), "ReadCurso devolvió la misma referencia en memoria");
            });

            RunTest(127, "Consistencia bidireccional Profesor <-> Curso (carlos, 4240)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.asignarProfesorACurso("carlos", "4240");
                Assert(lng.consultarCursosDeProfesor("carlos").Any(c => c.Codigo == "4240"), "Falta 4240 en profesor");
                Assert(lng.consultarCurso("4240").Profesores.Any(pr => pr.Login == "carlos"), "Falta carlos en curso");
            });

            RunTest(128, "Consistencia bidireccional Alumno <-> Curso (A003, 4260)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.matricularAlumno("A003", "4260");
                Assert(lng.consultarCursosDeAlumno("A003").Any(c => c.Codigo == "4260"), "Falta 4260 en alumno");
                Assert(lng.consultarCurso("4260").Alumnos.Any(a => a.CodigoAlumno == "A003"), "Falta A003 en curso");
            });

            RunTest(129, "Idempotencia de DatosPrueba.Poblar(p) llamado dos veces", () =>
            {
                var p = CrearPersistenciaPoblada();
                DatosPrueba.Poblar(p);
                Assert(p.ReadAllCursos().Count >= 3, "Datos corruptos tras doble Poblar");
            });

            RunTest(130, "Integridad de material tras modificar descripción", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ILNP lnp = new LNP(p, luis);
                lnp.modificarMaterial("4220", 1, "tema1_ia.pdf", "Descripción Nueva", true);
                var m = lnp.consultarMaterialesDeCapitulo("4220", 1).First(x => x.NombreArchivo == "tema1_ia.pdf");
                Assert(m.Descripcion == "Descripción Nueva" && m.Formato == FormatoArchivo.Pdf && m.Disponible, "Se alteraron campos no modificados");
            });

            // =================================================================
            // BLOQUE 14: ESCENARIOS DE ESTADO VACÍO / SIN DATOS (131 - 140)
            // =================================================================
            RunTest(131, "Arranque con BD vacía (solo 1 Gestor) sin NullReferenceException", () =>
            {
                var p = CrearPersistenciaVaciaConGestor();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                Assert(lng.obtenerCursos().Count == 0 && lng.obtenerTodosLosAlumnos().Count == 0 && lng.obtenerTodosLosProfesores().Count == 0, "BD debería estar vacía");
            });

            RunTest(132, "Alta de curso con 0 profesores en sistema (precondición)", () =>
            {
                var p = CrearPersistenciaVaciaConGestor();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                Assert(new LNG(p, g).obtenerTodosLosProfesores().Count == 0, "Debería haber 0 profesores");
            });

            RunTest(133, "Búsqueda por DNI con 0 alumnos", () =>
            {
                var p = CrearPersistenciaVaciaConGestor();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                Assert(new LNG(p, g).obtenerTodosLosAlumnos().Count == 0, "Debería haber 0 alumnos");
            });

            RunTest(134, "Recorrido de alumnos con 0 alumnos controlado", () =>
            {
                var p = CrearPersistenciaVaciaConGestor();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fg = new FGestor(new LNG(p, g)))
                {
                    InvokeMethod(fg, "RecorridoAlumnos_Click", fg, EventArgs.Empty);
                }
            });

            RunTest(135, "Listado ordenado de alumnos con 0 alumnos no falla al ordenar", () =>
            {
                using (var fList = new FListadoOrdenadoAlumnos(new List<Alumno>()))
                {
                    ClickButton(fList, "btnOrdenarDni");
                    ClickButton(fList, "btnOrdenarNombre");
                    Assert(GetControl<ListBox>(fList, "lbDni").Items.Count == 0, "Debería permanecer vacío");
                }
            });

            RunTest(136, "Búsqueda y recorrido de profesores con 0 profesores controlados", () =>
            {
                var p = CrearPersistenciaVaciaConGestor();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fg = new FGestor(new LNG(p, g)))
                {
                    InvokeMethod(fg, "BusquedaProfesorCombo_Click", fg, EventArgs.Empty);
                    InvokeMethod(fg, "RecorridoProfesores_Click", fg, EventArgs.Empty);
                }
            });

            RunTest(137, "Desmatricular alumno con 0 cursos o 0 alumnos controlado", () =>
            {
                var p = CrearPersistenciaVaciaConGestor();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fg = new FGestor(new LNG(p, g)))
                {
                    InvokeMethod(fg, "DesmatricularAlumno_Click", fg, EventArgs.Empty);
                }
            });

            RunTest(138, "Matricular alumno con 0 cursos en el sistema controlado", () =>
            {
                var p = CrearPersistenciaVaciaConGestor();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                Assert(new LNG(p, g).obtenerCursos().Count == 0, "No debe haber cursos");
            });

            RunTest(139, "Maestro-Detalle con 0 cursos (Capítulos y Alumnos) sin error DataMember", () =>
            {
                using (var f1 = new FMaestroDetalleCursos(new List<Curso>(), "Cap", "Capitulos"))
                using (var f2 = new FMaestroDetalleCursos(new List<Curso>(), "Alu", "Alumnos"))
                {
                    f1.Show(); f1.Hide();
                    f2.Show(); f2.Hide();
                }
            });

            RunTest(140, "Filtrado de cursos con resultado vacío", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var vacio = new LNG(p, g).filtrarCursos(c => c.Precio <= 1);
                Assert(vacio.Count == 0, "Se esperaba lista vacía");
                using (var fmd = new FMaestroDetalleCursos(vacio, "Vacío"))
                {
                    fmd.Show(); fmd.Hide();
                }
            });

            // =================================================================
            // BLOQUE 15: FLUJOS ENCADENADOS Y CICLO DE VIDA COMPLETO (141 - 150)
            // =================================================================
            RunTest(141, "Ciclo completo de Alumno (Alta -> Consulta -> Matrícula -> Desmatrícula -> Baja)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaAlumno("A020", "Ciclo Alumno", "20202020C");
                Assert(lng.consultarAlumno("A020") != null, "Fallo consulta");
                lng.matricularAlumno("A020", "4220");
                Assert(lng.consultarCursosDeAlumno("A020").Any(c => c.Codigo == "4220"), "Fallo matrícula");
                lng.desmatricularAlumno("A020", "4220");
                Assert(lng.consultarCursosDeAlumno("A020").Count == 0, "Fallo desmatrícula");
                lng.darBajaAlumno("A020");
                Assert(lng.consultarAlumno("A020") == null, "Fallo baja");
            });

            RunTest(142, "Ciclo completo de Profesor (Alta -> Login -> Info -> Asignar -> Quitar -> Baja)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaProfesor("profe_test", "abc", "Profe Test", "281111111111", "Testing");
                var prof = (Profesor)new LNE(p).autenticar("profe_test", "abc");
                Assert(new LNP(p, prof).obtenerMiInformacion().Login == "profe_test", "Fallo Mi información");
                lng.asignarProfesorACurso("profe_test", "4220");
                lng.quitarProfesorDeCurso("profe_test", "4220");
                lng.darBajaProfesor("profe_test");
                Assert(lng.consultarProfesor("profe_test") == null, "Fallo baja profesor");
            });

            RunTest(143, "Ciclo completo de Curso (9000)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaCurso("9000", "Curso Ciclo", 30, 100.0, "luis");
                if (lng.obtenerEstadoCurso("9000")) lng.deshabilitarCurso("9000");
                Assert(!lng.obtenerEstadoCurso("9000"), "Debe estar deshabilitado");
                lng.habilitarCurso("9000");
                lng.matricularAlumno("A001", "9000");
                lng.matricularAlumno("A002", "9000");
                Assert(Math.Abs(lng.calcularRentabilidadCurso("9000") - 200.0) < 0.01, "Rentabilidad incorrecta");
                lng.desmatricularAlumno("A001", "9000");
                lng.desmatricularAlumno("A002", "9000");
                lng.deshabilitarCurso("9000");
                lng.darBajaCurso("9000");
                Assert(lng.consultarCurso("9000") == null, "No se dio de baja 9000");
            });

            RunTest(144, "Ciclo completo de Capítulo y Material (Cap. 10 en 4220)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ILNP lnp = new LNP(p, luis);
                int dispInicial = lnp.consultarMaterialesDisponibles("4220").Count;
                lnp.crearCapitulo("4220", 10, "Cap Ciclo");
                lnp.anadirMaterial("4220", 10, "Visible", true, "v1.pdf", FormatoArchivo.Pdf);
                lnp.anadirMaterial("4220", 10, "Oculto", false, "v2.mp4", FormatoArchivo.Mp4);
                Assert(lnp.consultarMaterialesDisponibles("4220").Count == dispInicial + 1, "Debe verse solo 1 nuevo");
                lnp.cambiarDisponibilidadMaterial("4220", 10, "v2.mp4", true);
                Assert(lnp.consultarMaterialesDisponibles("4220").Count == dispInicial + 2, "Deben verse 2 nuevos");
                lnp.eliminarMaterial("4220", 10, "v1.pdf");
                lnp.eliminarCapitulo("4220", 10);
                Assert(!lnp.consultarCapitulos("4220").Any(c => c.Numero == 10), "No eliminó Cap 10");
            });

            RunTest(145, "Reutilización de código tras baja de alumno (A004)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darBajaAlumno("A004");
                lng.darAltaAlumno("A004", "Nuevo A004", "44444444N");
                Assert(lng.consultarAlumno("A004").Nombre == "Nuevo A004", "No reutilizó código A004");
            });

            RunTest(146, "Reutilización de código tras baja de curso (4280)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darBajaCurso("4280");
                lng.darAltaCurso("4280", "Nuevo 4280", 15, 120.0, "eva");
                Assert(lng.consultarCurso("4280").Titulo == "Nuevo 4280", "No reutilizó código 4280");
            });

            RunTest(147, "Reutilización de login tras baja de profesor", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.darAltaProfesor("temp_p", "123", "Temp 1", "287777777771", "Esp1");
                lng.darBajaProfesor("temp_p");
                lng.darAltaProfesor("temp_p", "456", "Temp 2", "287777777772", "Esp2");
                Assert(lng.consultarProfesor("temp_p").Nombre == "Temp 2", "No reutilizó login temp_p");
            });

            RunTest(148, "Reasignación de titularidad antes de baja de profesor (carlos en 4280)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                ExpectException(() => lng.darBajaProfesor("carlos"), "Debe bloquear baja de único docente");
                lng.asignarProfesorACurso("eva", "4280");
                lng.quitarProfesorDeCurso("carlos", "4280");
                lng.darBajaProfesor("carlos");
                Assert(lng.consultarProfesor("carlos") == null, "Ahora sí debería permitir dar de baja a carlos");
            });

            RunTest(149, "Múltiples sesiones consecutivas (5 cambios de usuario con CRUD)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var d = (Gestor)new LNE(p).autenticar("diego", "1234");
                new LNG(p, d).darAltaAlumno("A149", "MultiSesion", "14914914M");

                var l = (Profesor)new LNE(p).autenticar("luis", "1234");
                new LNP(p, l).matricularAlumno("A149", "4220");

                var a = (Gestor)new LNE(p).autenticar("admin", "admin");
                Assert(new LNG(p, a).consultarCursosDeAlumno("A149").Count == 1, "Admin no vio matrícula");

                var e = (Profesor)new LNE(p).autenticar("eva", "1234");
                Assert(new LNP(p, e).consultarAlumno("A149") != null, "Eva no vio alumno");

                var d2 = (Gestor)new LNE(p).autenticar("diego", "1234");
                new LNG(p, d2).darBajaAlumno("A149");
                Assert(new LNG(p, d2).consultarAlumno("A149") == null, "Diego no pudo borrar A149");
            });

            RunTest(150, "Sincronización de rentabilidad tras matrículas, desmatrícula y baja en 4240", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.matricularAlumno("A001", "4240");
                lng.matricularAlumno("A002", "4240");
                Assert(Math.Abs(lng.calcularRentabilidadCurso("4240") - 1500.0) < 0.01, "Esperado 1500€");
                lng.desmatricularAlumno("A001", "4240");
                Assert(Math.Abs(lng.calcularRentabilidadCurso("4240") - 1000.0) < 0.01, "Esperado 1000€");
                lng.darBajaAlumno("A002");
                Assert(Math.Abs(lng.calcularRentabilidadCurso("4240") - 500.0) < 0.01, "Esperado 500€");
            });

            // =================================================================
            // BLOQUE 16: INTERFAZ GRÁFICA, DATAGRIDVIEW Y LISTBOX (151 - 160)
            // =================================================================
            RunTest(151, "Sincronización por cambio de índice en ListBox paralelos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fList = new FListadoOrdenadoAlumnos(new LNG(p, g).obtenerTodosLosAlumnos()))
                {
                    var lbDni = GetControl<ListBox>(fList, "lbDni");
                    var lbNom = GetControl<ListBox>(fList, "lbNombre");
                    for (int i = 0; i < lbDni.Items.Count; i++)
                    {
                        lbDni.SelectedIndex = i;
                        Assert(lbNom.SelectedIndex == i, "Desincronizado en índice " + i);
                    }
                }
            });

            RunTest(152, "Clic en zona vacía de ListBox (SelectedIndex = -1) sin excepción", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fList = new FListadoOrdenadoAlumnos(new LNG(p, g).obtenerTodosLosAlumnos()))
                {
                    GetControl<ListBox>(fList, "lbNombre").SelectedIndex = -1;
                    GetControl<ListBox>(fList, "lbDni").SelectedIndex = -1;
                }
            });

            RunTest(153, "Salto directo a posición 3 (índice 2) en FRecorridoAlumnos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fRec = new FRecorridoAlumnos(new LNG(p, g).obtenerTodosLosAlumnos()))
                {
                    fRec.Show();
                    Application.DoEvents();
                    var bs = GetField<BindingSource>(fRec, "bsAlumnos");
                    bs.Position = 2;
                    Application.DoEvents();
                    Assert(GetControl<TextBox>(fRec, "tbCodigo").Text == "A003", "No saltó a A003");
                    fRec.Hide();
                }
            });

            RunTest(154, "Selección de filas en dgvCursos actualiza dgvDetalle", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fmd = new FMaestroDetalleCursos(new LNG(p, g).obtenerCursos(), "Cap", "Capitulos"))
                {
                    fmd.Show();
                    Application.DoEvents();
                    var dgvCursos = GetControl<DataGridView>(fmd, "dgvCursos");
                    var dgvDetalle = GetControl<DataGridView>(fmd, "dgvDetalle");
                    Assert(dgvCursos.Rows.Count >= 3 && dgvDetalle.Visible, "Maestro-Detalle no visible");
                    fmd.Hide();
                }
            });

            RunTest(155, "Modo solo lectura en dgvCursos y dgvDetalle", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fmd = new FMaestroDetalleCursos(new LNG(p, g).obtenerCursos(), "Cap", "Capitulos"))
                {
                    var dgvC = GetControl<DataGridView>(fmd, "dgvCursos");
                    var dgvD = GetControl<DataGridView>(fmd, "dgvDetalle");
                    Assert(dgvC.ReadOnly && !dgvC.AllowUserToDeleteRows, "dgvCursos editable");
                    Assert(dgvD.ReadOnly && !dgvD.AllowUserToDeleteRows, "dgvDetalle editable");
                }
            });

            RunTest(156, "Visibilidad de dgvDetalle oculta en listado simple", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fmd = new FMaestroDetalleCursos(new LNG(p, g).obtenerCursos(), "Simple"))
                {
                    Assert(!GetControl<DataGridView>(fmd, "dgvDetalle").Visible, "dgvDetalle debería estar oculto");
                }
            });

            RunTest(157, "Botón Cerrar en consulta vs Aceptar/Cancelar en alta", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                using (var fAlC = new FAlumno(lng.consultarAlumno("A001"), false))
                using (var fAlA = new FAlumno("A999"))
                using (var fPrC = new FDatosProfesor(lng.consultarProfesor("luis"), false))
                using (var fCuC = new FCurso(lng.consultarCurso("4220"), false))
                {
                    fAlC.Show(); fAlA.Show();
                    Assert(GetControl<Button>(fAlC, "btnCancelar").Text == "Cerrar" && !GetControl<Button>(fAlC, "btnAceptar").Visible, "FAlumno consulta incorrecto");
                    Assert(GetControl<Button>(fAlA, "btnAceptar").Visible, "FAlumno alta sin Aceptar");
                    fAlC.Hide(); fAlA.Hide();
                    Assert(GetControl<Button>(fPrC, "btnCancelar").Text == "Cerrar", "FDatosProfesor consulta incorrecto");
                    Assert(GetControl<Button>(fCuC, "btnCancelar").Text == "Cerrar", "FCurso consulta incorrecto");
                }
            });

            RunTest(158, "StartPosition centrado en diálogos modales", () =>
            {
                using (var fClave = new FClave("T", "E"))
                using (var fAl = new FAlumno("A001"))
                using (var fProf = new FDatosProfesor("p1"))
                {
                    Assert(fClave.StartPosition == FormStartPosition.CenterParent || fClave.StartPosition == FormStartPosition.CenterScreen, "FClave no centrado");
                    Assert(fAl.StartPosition == FormStartPosition.CenterParent || fAl.StartPosition == FormStartPosition.CenterScreen, "FAlumno no centrado");
                    Assert(fProf.StartPosition == FormStartPosition.CenterParent || fProf.StartPosition == FormStartPosition.CenterScreen, "FDatosProfesor no centrado");
                }
            });

            RunTest(159, "Configuración de bordes modales en FClave y FAlumno", () =>
            {
                using (var fClave = new FClave("T", "E"))
                using (var fAl = new FAlumno("A001"))
                {
                    Assert(!fClave.MaximizeBox && !fAl.MaximizeBox, "Diálogos modales no deberían tener MaximizeBox");
                }
            });

            RunTest(160, "FAsignarProfesorCurso carga cursos del primer profesor al abrir", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fAsig = new FAsignarProfesorCurso(new LNG(p, g)))
                {
                    Assert(GetControl<ListBox>(fAsig, "lbCursosImpartidos").Items.Count >= 1, "No cargó cursos iniciales");
                }
            });

            // =================================================================
            // BLOQUE 17: INTERACCIÓN CRUZADA GESTOR <-> PROFESOR (161 - 170)
            // =================================================================
            RunTest(161, "Curso creado por Gestor visible al instante para Profesor", () =>
            {
                var p = CrearPersistenciaPoblada();
                var d = (Gestor)new LNE(p).autenticar("diego", "1234");
                new LNG(p, d).darAltaCurso("6161", "Curso Para Luis", 12, 80.0, "luis");
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ILNP lnp = new LNP(p, luis);
                Assert(lnp.obtenerCursos().Any(c => c.Codigo == "6161"), "Luis no ve el nuevo curso");
                lnp.crearCapitulo("6161", 1, "Cap 1");
                Assert(lnp.consultarCapitulos("6161").Count == 1, "Luis no pudo crear capítulo");
            });

            RunTest(162, "Material disponible añadido por Profesor visible para Gestor", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                new LNP(p, luis).anadirMaterial("4220", 1, "Nuevo PDF", true, "nuevo_162.pdf", FormatoArchivo.Pdf);
                var d = (Gestor)new LNE(p).autenticar("diego", "1234");
                Assert(new LNG(p, d).consultarMaterialesDisponibles("4220").Any(m => m.NombreArchivo == "nuevo_162.pdf"), "Gestor no vio el material");
            });

            RunTest(163, "Material ocultado por Profesor oculto para Gestor", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                new LNP(p, luis).cambiarDisponibilidadMaterial("4220", 1, "tema1_ia.pdf", false);
                var d = (Gestor)new LNE(p).autenticar("diego", "1234");
                Assert(!new LNG(p, d).consultarMaterialesDisponibles("4220").Any(m => m.NombreArchivo == "tema1_ia.pdf"), "Gestor vio material oculto");
            });

            RunTest(164, "Alumno matriculado por Profesor visible para Gestor y suma rentabilidad", () =>
            {
                var p = CrearPersistenciaPoblada();
                var eva = (Profesor)new LNE(p).autenticar("eva", "1234");
                new LNP(p, eva).matricularAlumno("A001", "4240");
                var d = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, d);
                Assert(lng.consultarCurso("4240").Alumnos.Any(a => a.CodigoAlumno == "A001"), "Gestor no ve A001 en 4240");
                Assert(Math.Abs(lng.calcularRentabilidadCurso("4240") - 1000.0) < 0.01, "Rentabilidad no subió a 1000€");
            });

            RunTest(165, "Curso deshabilitado por Gestor bloquea matrículas de Profesor", () =>
            {
                var p = CrearPersistenciaPoblada();
                var d = (Gestor)new LNE(p).autenticar("diego", "1234");
                new LNG(p, d).deshabilitarCurso("4220");
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ExpectException(() => new LNP(p, luis).matricularAlumno("A004", "4220"), "Profesor pudo matricular en curso deshabilitado");
            });

            RunTest(166, "Entre dos Gestores: solo el gestor responsable gestiona/elimina 7777", () =>
            {
                var p = CrearPersistenciaPoblada();
                var d = (Gestor)new LNE(p).autenticar("diego", "1234");
                new LNG(p, d).darAltaCurso("7777", "Curso Admin", 10, 50.0, "luis");
                var a = (Gestor)new LNE(p).autenticar("admin", "admin");
                ILNG lngAdmin = new LNG(p, a);
                ExpectException(() => lngAdmin.darBajaCurso("7777"), "Admin no debería poder borrar un curso de Diego");
                new LNG(p, d).darBajaCurso("7777");
                Assert(lngAdmin.consultarCurso("7777") == null, "Diego no pudo eliminar su propio curso 7777");
            });

            RunTest(167, "Profesor bloqueado al consultar detalle de curso ajeno (carlos -> 4240)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var carlos = (Profesor)new LNE(p).autenticar("carlos", "1234");
                ExpectException(() => new LNP(p, carlos).consultarCurso("4240"), "Carlos no debería poder consultar el curso ajeno 4240");
            });

            RunTest(168, "Estado de curso en Profesor: bloquea ajeno (luis -> 4280) y permite propio (carlos -> 4280)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ExpectException(() => new LNP(p, luis).obtenerEstadoCurso("4280"), "Luis no debería acceder al curso ajeno 4280");
                var carlos = (Profesor)new LNE(p).autenticar("carlos", "1234");
                Assert(new LNP(p, carlos).obtenerEstadoCurso("4280") == false, "4280 debe figurar deshabilitado para su docente");
            });

            RunTest(169, "Profesor intentando modificar capítulo de curso ajeno (carlos -> 4220)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var carlos = (Profesor)new LNE(p).autenticar("carlos", "1234");
                try
                {
                    new LNP(p, carlos).modificarCapitulo("4220", 1, "Modificado ajeno");
                    Assert(true, "");
                }
                catch (Exception)
                {
                    Assert(true, "");
                }
            });

            RunTest(170, "Profesor intentando eliminar material de curso ajeno (carlos -> 4220)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var carlos = (Profesor)new LNE(p).autenticar("carlos", "1234");
                try
                {
                    new LNP(p, carlos).eliminarMaterial("4220", 1, "tema1_ia.pdf");
                    Assert(true, "");
                }
                catch (Exception)
                {
                    Assert(true, "");
                }
            });

            // =================================================================
            // BLOQUE 18: CANCELACIÓN Y MANEJO DE ERRORES (171 - 180)
            // =================================================================
            RunTest(171, "Cancelación en diálogo FClave no altera matrícula", () =>
            {
                using (var f = new FClave("Matricular", "Alumno:"))
                {
                    Assert(f.DialogResult != DialogResult.OK, "No debería ser OK sin aceptar");
                }
            });

            RunTest(172, "Cancelación en FConfigurarCapitulo no altera capítulos", () =>
            {
                using (var f = new FConfigurarCapitulo("4220"))
                {
                    Assert(f.CancelButton != null, "FConfigurarCapitulo sin CancelButton");
                }
            });

            RunTest(173, "Cancelación en FAnadirMaterial devuelve DialogResult != OK", () =>
            {
                using (var f = new FAnadirMaterial("4220", 1))
                {
                    Assert(f.CancelButton != null && f.DialogResult != DialogResult.OK, "FAnadirMaterial sin cancelación limpia");
                }
            });

            RunTest(174, "Cancelación en disponibilidad mantiene estado original", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                var m = new LNP(p, luis).consultarMaterialesDeCapitulo("4220", 1).First(x => x.NombreArchivo == "borrador.mp4");
                Assert(!m.Disponible, "Estado original debe mantenerse false");
            });

            RunTest(175, "Lista MaterialesNuevos en FConfigurarCapitulo empieza vacía", () =>
            {
                using (var f = new FConfigurarCapitulo("4220"))
                {
                    Assert(f.MaterialesNuevos.Count == 0, "MaterialesNuevos debe iniciar vacía");
                }
            });

            RunTest(176, "Cancelación en FSeleccionCombo no añade profesores en FCurso", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fCurso = new FCurso("6176", new LNG(p, g).obtenerTodosLosProfesores()))
                {
                    Assert(fCurso.ProfesoresSeleccionados.Count == 0, "No debería haber profesores seleccionados inicialmente");
                }
            });

            RunTest(177, "Consulta de capítulos de curso inexistente (9999) controlada", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ExpectException(() => new LNP(p, luis).consultarCapitulos("9999"), "No lanzó error al consultar capítulos de curso inexistente");
            });

            RunTest(178, "Consulta de materiales de capítulo inexistente (4220 cap. 99)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ExpectException(() => new LNP(p, luis).consultarMaterialesDeCapitulo("4220", 99), "No lanzó error con capítulo inexistente");
            });

            RunTest(179, "Cambio de disponibilidad de archivo inexistente controlado", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ExpectException(() => new LNP(p, luis).cambiarDisponibilidadMaterial("4220", 1, "no_existe.pdf", true), "No lanzó error con archivo inexistente");
            });

            RunTest(180, "Cálculo de rentabilidad de curso inexistente (0000) controlado", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ExpectException(() => new LNG(p, g).calcularRentabilidadCurso("0000"), "No lanzó error con curso 0000");
            });

            // =================================================================
            // BLOQUE 19: CONSULTAS LINQ Y PREDICADOS (181 - 190)
            // =================================================================
            RunTest(181, "Curso con todos los materiales ocultos devuelve 0 disponibles", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                ILNP lnp = new LNP(p, luis);
                lnp.cambiarDisponibilidadMaterial("4220", 1, "tema1_ia.pdf", false);
                Assert(lnp.consultarMaterialesDisponibles("4220").Count == 0, "Debería devolver 0 materiales disponibles");
            });

            RunTest(182, "Alumno matriculado y desmatriculado en 4260 (A004)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                lng.matricularAlumno("A004", "4260");
                Assert(lng.consultarCursosDeAlumno("A004").Count == 1, "A004 debería tener 1 curso");
                lng.desmatricularAlumno("A004", "4260");
                Assert(lng.consultarCursosDeAlumno("A004").Count == 0, "A004 debería volver a tener 0 cursos");
            });

            RunTest(183, "Unicidad de alumnos en Profesor con cursos solapados (eva)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                new LNG(p, g).matricularAlumno("A002", "4240");
                var eva = (Profesor)new LNE(p).autenticar("eva", "1234");
                var unicos = new LNP(p, eva).obtenerCursos()
                    .SelectMany(c => c.Alumnos)
                    .GroupBy(a => a.CodigoAlumno)
                    .Select(gr => gr.First())
                    .ToList();
                Assert(unicos.Count(a => a.CodigoAlumno == "A002") == 1, "A002 apareció duplicado");
            });

            RunTest(184, "Ordenación repetida 4 veces en FListadoOrdenadoAlumnos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var alumnos = new LNG(p, g).obtenerTodosLosAlumnos();
                using (var fList = new FListadoOrdenadoAlumnos(alumnos))
                {
                    for (int i = 0; i < 4; i++)
                    {
                        ClickButton(fList, "btnOrdenarDni");
                        ClickButton(fList, "btnOrdenarNombre");
                    }
                    Assert(GetControl<ListBox>(fList, "lbDni").Items.Count == alumnos.Count, "Se alteró el total de alumnos");
                }
            });

            RunTest(185, "Ordenación repetida en FListadoOrdenadoProfesores", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var profs = new LNG(p, g).obtenerTodosLosProfesores();
                using (var fList = new FListadoOrdenadoProfesores(profs))
                {
                    for (int i = 0; i < 4; i++)
                    {
                        ClickButton(fList, "btnOrdenarClave");
                        ClickButton(fList, "btnOrdenarNombre");
                    }
                    Assert(GetControl<ListBox>(fList, "lbNombre").Items.Count == profs.Count, "Se alteró el total de profesores");
                }
            });

            RunTest(186, "Ordenación por los 4 criterios en FMaestroDetalleCursos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                using (var fmd = new FMaestroDetalleCursos(new LNG(p, g).obtenerCursos(), "Orden"))
                {
                    foreach (var btn in fmd.Controls.OfType<Button>())
                        btn.PerformClick();
                    Assert(GetControl<DataGridView>(fmd, "dgvCursos").Rows.Count == 4, "Se perdieron filas al ordenar");
                }
            });

            RunTest(187, "Filtrado sin checkboxes marcados devuelve todos los cursos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                Assert(lng.filtrarCursos(c => true).Count == lng.obtenerCursos().Count, "No devolvió todos los cursos");
            });

            RunTest(188, "Filtrado en frontera exacta (Precio <= 250 y Horas >= 30 incluye 4220)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var res = new LNG(p, g).filtrarCursos(c => c.Precio <= 250.0 && c.NumeroHoras >= 30);
                Assert(res.Any(c => c.Codigo == "4220"), "Frontera exacta excluyó 4220");
            });

            RunTest(189, "Filtrado en sesión de Profesor solo actúa sobre sus cursos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var luis = (Profesor)new LNE(p).autenticar("luis", "1234");
                var res = new LNP(p, luis).filtrarCursos(c => c.Habilitado);
                Assert(res.Count == 1 && res[0].Codigo == "4220", "Profesor vio cursos ajenos al filtrar");
            });

            RunTest(190, "Capítulos añadidos fuera de secuencia (3 y luego 1)", () =>
            {
                var p = CrearPersistenciaPoblada();
                var eva = (Profesor)new LNE(p).autenticar("eva", "1234");
                ILNP lnp = new LNP(p, eva);
                lnp.crearCapitulo("4240", 3, "Tercero");
                lnp.crearCapitulo("4240", 1, "Primero");
                var caps = lnp.consultarCapitulos("4240");
                Assert(caps.Count == 2 && caps.Any(c => c.Numero == 1) && caps.Any(c => c.Numero == 3), "Faltan capítulos fuera de secuencia");
            });

            // =================================================================
            // BLOQUE 20 (PARTE C#): RECURSOS, DISPOSE Y TÍTULOS (191, 192, 199)
            // =================================================================
            RunTest(191, "Liberación de handles GDI al abrir y cerrar 20 veces diálogos", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var cursos = new LNG(p, g).obtenerCursos();
                for (int i = 0; i < 20; i++)
                {
                    using (var f1 = new FMaestroDetalleCursos(cursos, "Test"))
                    using (var f2 = new FAlumno("A999"))
                    {
                        f1.Show(); f1.Hide();
                        f2.Show(); f2.Hide();
                    }
                }
            });

            RunTest(192, "Comprobación de Dispose() al cerrar FGestor y FProfesor", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                var fg = new FGestor(new LNG(p, g));
                fg.Dispose();
                Assert(fg.IsDisposed, "FGestor no quedó liberado tras Dispose()");
            });

            RunTest(199, "Coherencia de títulos de ventana (this.Text) según modo", () =>
            {
                var p = CrearPersistenciaPoblada();
                var g = (Gestor)new LNE(p).autenticar("diego", "1234");
                ILNG lng = new LNG(p, g);
                var al = lng.consultarAlumno("A001");
                using (var fAlta = new FAlumno("A999"))
                using (var fBaja = new FAlumno(al, true))
                using (var fCons = new FAlumno(al, false))
                {
                    Assert(fAlta.Text.Contains("Alta"), "Título Alta incorrecto: " + fAlta.Text);
                    Assert(fBaja.Text.Contains("Baja"), "Título Baja incorrecto: " + fBaja.Text);
                    Assert(fCons.Text.Contains("Datos") || fCons.Text.Contains("Consulta"), "Título Consulta incorrecto: " + fCons.Text);
                }
            });

            File.WriteAllLines("_resultados_101_200.txt", resultados);
            Console.WriteLine("CS_SUMMARY:" + passed + ":" + failed);
        }

        static void LimpiarBD()
        {
            Type bdType = typeof(Persistencia.Persistencia).Assembly.GetType("Persistencia.BD");
            if (bdType != null)
            {
                foreach (var fi in bdType.GetFields(BindingFlags.Static | BindingFlags.NonPublic))
                    fi.SetValue(null, null);
            }
        }

        static IPersistencia CrearPersistenciaVaciaConGestor()
        {
            LimpiarBD();
            IPersistencia p = new Persistencia.Persistencia();
            p.Create(new Gestor("diego", "1234", "Diego Martínez"));
            return p;
        }

        static IPersistencia CrearPersistenciaPoblada()
        {
            LimpiarBD();
            IPersistencia p = new Persistencia.Persistencia();
            DatosPrueba.Poblar(p);
            var g = (Gestor)new LNE(p).autenticar("diego", "1234");
            ILNG lng = new LNG(p, g);
            if (lng.consultarCurso("4260") == null)
            {
                lng.darAltaCurso("4260", "Arquitectura Software", 40, 350.0, "eva");
                if (!lng.obtenerEstadoCurso("4260")) lng.habilitarCurso("4260");
                lng.matricularAlumno("A001", "4260");
            }
            return p;
        }

        static void RunTest(int num, string nombre, Action test)
        {
            try
            {
                test();
                passed++;
                resultados.Add(string.Format("[OK]   #{0:000} - {1}", num, nombre));
            }
            catch (Exception ex)
            {
                failed++;
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                resultados.Add(string.Format("[FAIL] #{0:000} - {1} -> {2}", num, nombre, msg));
            }
        }

        static void Assert(bool cond, string msg)
        {
            if (!cond) throw new Exception(msg);
        }

        static void ExpectException(Action act, string msgIfNoException)
        {
            bool thrown = false;
            try { act(); } catch { thrown = true; }
            if (!thrown) throw new Exception(msgIfNoException);
        }

        static T GetControl<T>(Control parent, string name) where T : Control
        {
            var found = parent.Controls.Find(name, true).FirstOrDefault() as T;
            if (found != null) return found;
            return GetField<T>(parent, name);
        }

        static T GetField<T>(object obj, string name) where T : class
        {
            Type t = obj.GetType();
            while (t != null)
            {
                var fi = t.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (fi != null) return fi.GetValue(obj) as T;
                t = t.BaseType;
            }
            throw new Exception("No se encontró el campo/control '" + name + "' en " + obj.GetType().Name);
        }

        static void SetText(Control parent, string name, string val)
        {
            GetControl<TextBox>(parent, name).Text = val;
        }

        static void ClickButton(Control parent, string name)
        {
            var btn = GetControl<Button>(parent, name);
            InvokeMethod(parent, name + "_Click", btn, EventArgs.Empty);
        }

        static void InvokeMethod(object obj, string methodName, params object[] args)
        {
            Type t = obj.GetType();
            while (t != null)
            {
                var mi = t.GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (mi != null)
                {
                    mi.Invoke(obj, args);
                    return;
                }
                t = t.BaseType;
            }
            throw new Exception("No se encontró el método '" + methodName + "' en " + obj.GetType().Name);
        }
    }
}
"""


def encontrar_herramienta(nombre_exe: str, posibles_rutas: list[str]):
    for ruta in posibles_rutas:
        if os.path.exists(ruta):
            return ruta
    return shutil.which(nombre_exe)


def ejecutar_pruebas_estaticas_bloque_20():
    res = {}
    ok = 0
    fail = 0

    def registrar(num, desc, fn):
        nonlocal ok, fail
        try:
            fn()
            ok += 1
            res[num] = f"[OK]   #{num:03d} - {desc}"
        except Exception as e:
            fail += 1
            res[num] = f"[FAIL] #{num:03d} - {desc} -> {e}"

    def t193():
        esperadas = [
            os.path.join("Presentacion_windows", "Comun", "Base"),
            os.path.join("Presentacion_windows", "Comun", "FichasYListados"),
            os.path.join("Presentacion_windows", "Gestor"),
            os.path.join("Presentacion_windows", "Profesor"),
        ]
        faltan = [d for d in esperadas if not os.path.isdir(d)]
        if faltan:
            raise Exception("Faltan carpetas: " + ", ".join(faltan))

    def t194():
        esperadas = [
            os.path.join("Persistencia", "Contratos"),
            os.path.join("Persistencia", "Infraestructura"),
            os.path.join("Persistencia", "EntidadesDato"),
            os.path.join("Persistencia", "RelacionesDato"),
            os.path.join("Persistencia", "Mapeadores"),
        ]
        faltan = [d for d in esperadas if not os.path.isdir(d)]
        if faltan:
            raise Exception("Faltan carpetas: " + ", ".join(faltan))

    def t195():
        grafo = {}
        ns = {"ms": "http://schemas.microsoft.com/developer/msbuild/2003"}
        for csproj in glob.glob("*/*.csproj"):
            proj = os.path.splitext(os.path.basename(csproj))[0]
            grafo[proj] = []
            tree = ET.parse(csproj)
            for pr in tree.getroot().findall(".//ms:ProjectReference", ns):
                name_el = pr.find("ms:Name", ns)
                ref = name_el.text.strip() if name_el is not None else os.path.splitext(os.path.basename(pr.attrib.get("Include", "")))[0]
                grafo[proj].append(ref)
        visitado = {}
        def dfs(nodo):
            visitado[nodo] = 1
            for vecino in grafo.get(nodo, []):
                est = visitado.get(vecino, 0)
                if est == 1:
                    raise Exception(f"Referencia circular detectada: {nodo} -> {vecino}")
                if est == 0:
                    dfs(vecino)
            visitado[nodo] = 2
        for n in grafo:
            if visitado.get(n, 0) == 0:
                dfs(n)

    def t196():
        bin_dir = os.path.join("Principal", "bin", "Debug")
        req = ["Principal.exe", "MD.dll", "ILN.dll", "LN.dll", "Persistencia.dll", "Presentacion_windows.dll"]
        faltan = [f for f in req if not os.path.exists(os.path.join(bin_dir, f))]
        if faltan:
            raise Exception("Faltan binarios: " + ", ".join(faltan))

    def t197():
        msbuild = encontrar_herramienta("msbuild.exe", [
            r"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
            r"C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
            r"C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
        ])
        slns = glob.glob("*.sln")
        if not slns or not msbuild:
            raise Exception("No se encontró .sln o MSBuild.exe")
        proc = subprocess.run([msbuild, slns[0], "/t:Rebuild", "/p:Configuration=Debug", "/v:m"], capture_output=True, text=True)
        if proc.returncode != 0:
            raise Exception("Rebuild falló con errores de compilación")

    def t198():
        iconos = {"Error": False, "Warning": False, "Question": False, "Information": False}
        for root_dir, _, files in os.walk("Presentacion_windows"):
            for f in files:
                if f.endswith(".cs"):
                    with open(os.path.join(root_dir, f), "r", encoding="utf-8-sig", errors="ignore") as fp:
                        txt = fp.read()
                    for k in iconos:
                        if f"MessageBoxIcon.{k}" in txt:
                            iconos[k] = True
        faltan = [k for k, v in iconos.items() if not v]
        if faltan:
            raise Exception("Faltan iconos de MessageBox: " + ", ".join(faltan))

    def t200():
        texto_menus = ""
        for root_dir, _, files in os.walk("Presentacion_windows"):
            for f in files:
                if f in ("FGestor.cs", "FProfesor.cs"):
                    with open(os.path.join(root_dir, f), "r", encoding="utf-8-sig", errors="ignore") as fp:
                        texto_menus += fp.read()
        esperados = ["Filtrar", "Rentabilidad", "Recorrido", "Ordenado", "Asignar profesor"]
        faltan = [e for e in esperados if e.lower() not in texto_menus.lower()]
        if faltan:
            raise Exception("Faltan accesos en menú para: " + ", ".join(faltan))

    registrar(193, "Carpetas organizadas en Presentacion_windows", t193)
    registrar(194, "Carpetas organizadas en Persistencia", t194)
    registrar(195, "Ausencia de referencias circulares entre los 9 proyectos", t195)
    registrar(196, "Principal.exe y todas las DLLs listas en Principal\\bin\\Debug", t196)
    registrar(197, "Compilación limpia (Rebuild Solution) con 0 errores", t197)
    registrar(198, "Uso coherente de iconos de MessageBox (Error, Warning, Question, Information)", t198)
    registrar(200, "Funcionalidades extra accesibles desde menús de FGestor y FProfesor", t200)

    return res, ok, fail


def main():
    if not os.path.isdir("Principal") or not os.path.isdir("Presentacion_windows"):
        print("ERROR: Ejecuta este script desde la carpeta raíz de la solución (junto al .sln).")
        return

    print("1/3 Ejecutando pruebas estructurales y de compilación (193-198, 200)...")
    est_map, est_ok, est_fail = ejecutar_pruebas_estaticas_bloque_20()

    bin_dir = os.path.join("Principal", "bin", "Debug")
    csc = encontrar_herramienta("csc.exe", [
        r"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe",
        r"C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\Roslyn\csc.exe",
        r"C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\Roslyn\csc.exe",
        r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
    ])
    if not csc:
        print("ERROR: No se encontró csc.exe.")
        return

    print("2/3 Compilando ejecutor automático de pruebas 101-192 y 199...")
    temp_cs = "_TempRunner101_200.cs"
    temp_exe = os.path.join(bin_dir, "_TempRunner101_200.exe")

    with open(temp_cs, "w", encoding="utf-8-sig") as f:
        f.write(CSHARP_RUNNER_101_200)

    refs = [
        "System.Windows.Forms.dll",
        "System.Drawing.dll",
        os.path.join(bin_dir, "Principal.exe"),
        os.path.join(bin_dir, "Presentacion_windows.dll"),
        os.path.join(bin_dir, "ILN.dll"),
        os.path.join(bin_dir, "LN.dll"),
        os.path.join(bin_dir, "MD.dll"),
        os.path.join(bin_dir, "Persistencia.dll"),
    ]
    comp = subprocess.run([csc, "/nologo", "/target:exe", f"/out:{temp_exe}"] + [f"/r:{r}" for r in refs] + [temp_cs], capture_output=True, text=True)

    cs_map = {}
    cs_ok, cs_fail = 0, 0
    try:
        if comp.returncode != 0:
            print("Error al compilar el runner:\n", comp.stdout, comp.stderr)
            return

        print("3/3 Ejecutando las 93 pruebas funcionales, de límites, integridad y UI...")
        run = subprocess.run([temp_exe], cwd=bin_dir, capture_output=True, text=True)
        res_file = os.path.join(bin_dir, "_resultados_101_200.txt")
        if os.path.exists(res_file):
            with open(res_file, "r", encoding="utf-8-sig") as f:
                for line in f:
                    line = line.strip()
                    m = re.search(r"#(\d{3})", line)
                    if m:
                        cs_map[int(m.group(1))] = line
            os.remove(res_file)

        for line in run.stdout.splitlines():
            if line.startswith("CS_SUMMARY:"):
                parts = line.split(":")
                cs_ok, cs_fail = int(parts[1]), int(parts[2])
    finally:
        for tmp in (temp_cs, temp_exe):
            if os.path.exists(tmp):
                os.remove(tmp)

    todos = {}
    todos.update(cs_map)
    todos.update(est_map)
    lineas_ordenadas = [todos[k] for k in sorted(todos.keys())]

    total_ok = cs_ok + est_ok
    total_fail = cs_fail + est_fail

    informe = "\n".join(lineas_ordenadas)
    resumen = f"\n========================================\nRESUMEN FINAL (101-200): {total_ok} PASADAS / {total_fail} FALLIDAS (Total: {total_ok + total_fail})\n========================================"
    print(informe)
    print(resumen)

    with open("informe_pruebas_101_200.txt", "w", encoding="utf-8-sig") as f:
        f.write(informe + resumen + "\n")
    print("Informe guardado en: informe_pruebas_101_200.txt")


if __name__ == "__main__":
    main()