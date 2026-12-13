using System;
using System.Collections.Generic;
using System.Linq;
using MD;

namespace Persistencia
{
    /// <summary>
    /// Implementación en memoria de IPersistencia encargada de las operaciones CRUD y de relaciones sobre BD.
    /// </summary>
    public class Persistencia : IPersistencia
    {
        private readonly Transformadores transformadores = new Transformadores();

        /// <summary>
        /// Inserta un nuevo empleado (Gestor o Profesor) en la tabla de empleados.
        /// </summary>
        /// <param name="e">Instancia de Empleado del modelo de dominio a almacenar.</param>
        /// <pre>El parámetro e no debe ser null y su Login no debe existir previamente en BD.TablaEmpleados.</pre>
        /// <pos>El empleado queda transformado a EmpleadoDato y almacenado en BD.TablaEmpleados.</pos>
        public void Create(Empleado e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            BD.TablaEmpleados.Add(transformadores.AEmpleadoDato(e));
        }

        /// <summary>
        /// Recupera un empleado a partir de su identificador único de acceso (login).
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado.</param>
        /// <pre>El parámetro login debe estar inicializado.</pre>
        /// <pos>Devuelve la instancia de Gestor o Profesor correspondiente si existe; en caso contrario, devuelve null.</pos>
        public Empleado ReadEmpleado(string login)
        {
            if (string.IsNullOrWhiteSpace(login) || !BD.TablaEmpleados.Contains(login))
                return null;
            return transformadores.AEmpleado(BD.TablaEmpleados[login]);
        }

        /// <summary>
        /// Comprueba si existe algún profesor registrado con el Número de la Seguridad Social indicado.
        /// </summary>
        /// <param name="nss">Número de la Seguridad Social a buscar.</param>
        /// <pre>El parámetro nss debe estar inicializado.</pre>
        /// <pos>Devuelve true si existe un profesor con ese NSS en BD.TablaEmpleados; false en caso contrario.</pos>
        public bool ExisteProfesorPorNss(string nss)
        {
            if (string.IsNullOrWhiteSpace(nss))
                return false;

            return BD.TablaEmpleados
                     .OfType<ProfesorDato>()
                     .Any(pd => pd.Nss == nss);
        }

        /// <summary>
        /// Actualiza los datos modificables de un empleado existente en la base de datos.
        /// </summary>
        /// <param name="e">Instancia de Empleado con los datos actualizados.</param>
        /// <pre>El parámetro e no debe ser null y debe existir previamente un registro con e.Login en BD.TablaEmpleados.</pre>
        /// <pos>El nombre, la contraseña y, si es Profesor, la especialidad quedan actualizados en BD.TablaEmpleados.</pos>
        public void Update(Empleado e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            if (!BD.TablaEmpleados.Contains(e.Login))
                throw new InvalidOperationException("El empleado no existe.");

            EmpleadoDato ed = BD.TablaEmpleados[e.Login];
            ed.Nombre = e.Nombre;
            ed.Psw = e.Contrasena;

            if (ed is ProfesorDato && e is Profesor)
                ((ProfesorDato)ed).Especialidad = ((Profesor)e).Especialidad;
        }

        /// <summary>
        /// Elimina un empleado y todas sus asignaciones de impartición de cursos de la base de datos.
        /// </summary>
        /// <param name="login">Identificador único del empleado a eliminar.</param>
        /// <pre>El parámetro login debe estar inicializado.</pre>
        /// <pos>El empleado es eliminado de BD.TablaEmpleados y sus registros asociados son eliminados de BD.TablaImparte.</pos>
        public void DeleteEmpleado(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return;

            List<string> clavesImparte = new List<string>();
            foreach (ImparteDato imp in BD.TablaImparte)
            {
                if (imp.LoginProfesor == login)
                    clavesImparte.Add(imp.Id);
            }
            foreach (string clave in clavesImparte)
                BD.TablaImparte.Remove(clave);

            if (BD.TablaEmpleados.Contains(login))
                BD.TablaEmpleados.Remove(login);
        }

        /// <summary>
        /// Obtiene el listado completo de todos los profesores almacenados en la base de datos.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias de Profesor existentes (vacía si no hay ninguno).</pos>
        public List<Profesor> ReadAllProfesores()
        {
            return BD.TablaEmpleados
                     .OfType<ProfesorDato>()
                     .Select(pd => (Profesor)transformadores.AEmpleado(pd))
                     .ToList();
        }

        /// <summary>
        /// Inserta un nuevo alumno en la tabla de alumnos.
        /// </summary>
        /// <param name="a">Instancia de Alumno del modelo de dominio que se desea almacenar.</param>
        /// <pre>El parámetro a no debe ser null y su CodigoAlumno no debe existir previamente en BD.TablaAlumnos.</pre>
        /// <pos>El alumno queda transformado a AlumnoDato y almacenado en BD.TablaAlumnos.</pos>
        public void Create(Alumno a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            BD.TablaAlumnos.Add(transformadores.AAlumnoDato(a));
        }

        /// <summary>
        /// Recupera un alumno a partir de su código identificador único obligatorio.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>Devuelve la instancia de Alumno correspondiente si existe; en caso contrario, devuelve null.</pos>
        public Alumno ReadAlumno(string codigoAlumno)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno) || !BD.TablaAlumnos.Contains(codigoAlumno))
                return null;
            return transformadores.AAlumno(BD.TablaAlumnos[codigoAlumno]);
        }

        /// <summary>
        /// Comprueba si existe algún alumno registrado con el DNI indicado.
        /// </summary>
        /// <param name="dni">Documento Nacional de Identidad a buscar.</param>
        /// <pre>El parámetro dni debe estar inicializado.</pre>
        /// <pos>Devuelve true si existe un alumno con ese DNI en BD.TablaAlumnos; false en caso contrario.</pos>
        public bool ExisteAlumnoPorDni(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni))
                return false;

            return BD.TablaAlumnos.Any(ad => ad.Dni == dni);
        }

        /// <summary>
        /// Actualiza los datos mutables de un alumno existente en la base de datos, manteniendo inmutables su código y DNI.
        /// </summary>
        /// <param name="a">Instancia de Alumno con los datos modificados.</param>
        /// <pre>El parámetro a no debe ser null y debe existir previamente un registro con a.CodigoAlumno en BD.TablaAlumnos.</pre>
        /// <pos>El nombre del alumno queda actualizado en BD.TablaAlumnos.</pos>
        public void Update(Alumno a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (!BD.TablaAlumnos.Contains(a.CodigoAlumno))
                throw new InvalidOperationException("El alumno no existe.");

            AlumnoDato ad = BD.TablaAlumnos[a.CodigoAlumno];
            ad.Nombre = a.Nombre;
        }

        /// <summary>
        /// Elimina un alumno y todas sus matrículas asociadas de la base de datos.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a eliminar.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>El alumno queda eliminado de BD.TablaAlumnos y sus matrículas son eliminadas de BD.TablaMatriculado.</pos>
        public void DeleteAlumno(string codigoAlumno)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                return;

            List<string> clavesMatricula = new List<string>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
            {
                if (mat.CodigoAlumno == codigoAlumno)
                    clavesMatricula.Add(mat.Id);
            }
            foreach (string clave in clavesMatricula)
                BD.TablaMatriculado.Remove(clave);

            if (BD.TablaAlumnos.Contains(codigoAlumno))
                BD.TablaAlumnos.Remove(codigoAlumno);
        }

        /// <summary>
        /// Obtiene el listado completo de todos los alumnos registrados en la base de datos.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias de Alumno almacenadas (vacía si no hay ninguno).</pos>
        public List<Alumno> ReadAllAlumnos()
        {
            List<Alumno> lista = new List<Alumno>();
            foreach (AlumnoDato ad in BD.TablaAlumnos)
                lista.Add(transformadores.AAlumno(ad));
            return lista;
        }

        /// <summary>
        /// Inserta un nuevo curso en la tabla de cursos y registra las asignaciones de sus profesores iniciales.
        /// </summary>
        /// <param name="c">Instancia de Curso del modelo de dominio con su gestor responsable y al menos un profesor asignado.</param>
        /// <pre>El parámetro c no debe ser null y su Codigo no debe existir previamente en BD.TablaCursos.</pre>
        /// <pos>El curso queda guardado en BD.TablaCursos y sus profesores vinculados en BD.TablaImparte.</pos>
        public void Create(Curso c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));

            BD.TablaCursos.Add(transformadores.ACursoDato(c));

            foreach (Profesor p in c.Profesores)
                AsignarProfesorACurso(p.Login, c.Codigo);
        }

        /// <summary>
        /// Recupera un curso completo reconstruyendo su gestor responsable, profesores, alumnos, capítulos y materiales.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado y, si el curso existe, debe mantener integridad con su gestor y al menos un profesor.</pre>
        /// <pos>Devuelve el objeto Curso completamente cargado si existe; en caso contrario, devuelve null.</pos>
        public Curso ReadCurso(string codigoCurso)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso) || !BD.TablaCursos.Contains(codigoCurso))
                return null;

            CursoDato cd = BD.TablaCursos[codigoCurso];
            Gestor gestor = ReadEmpleado(cd.IdGestor) as Gestor;
            List<Profesor> profesores = ReadProfesoresDeCurso(codigoCurso);

            if (gestor == null || profesores.Count == 0)
                throw new InvalidOperationException("Inconsistencia de datos: el curso no tiene gestor o profesor inicial.");

            Curso curso = new Curso(cd.Id, cd.Titulo, cd.NumeroHoras, cd.Precio, gestor, profesores[0], cd.Habilitado);

            for (int i = 1; i < profesores.Count; i++)
                curso.AsignarProfesor(profesores[i]);

            foreach (Alumno alumno in ReadAlumnosDeCurso(codigoCurso))
                curso.MatricularAlumno(alumno);

            foreach (Capitulo cap in ReadCapitulosDeCurso(codigoCurso))
                curso.AgregarCapitulo(cap);

            return curso;
        }

        /// <summary>
        /// Actualiza los datos generales y el estado de habilitación de un curso existente.
        /// </summary>
        /// <param name="c">Instancia de Curso con los datos actualizados.</param>
        /// <pre>El parámetro c no debe ser null y debe existir previamente un registro con c.Codigo en BD.TablaCursos.</pre>
        /// <pos>El título, las horas, el precio y el estado de habilitación del curso quedan actualizados en BD.TablaCursos.</pos>
        public void Update(Curso c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));
            if (!BD.TablaCursos.Contains(c.Codigo))
                throw new InvalidOperationException("El curso no existe.");

            CursoDato cd = BD.TablaCursos[c.Codigo];
            cd.Titulo = c.Titulo;
            cd.NumeroHoras = c.NumeroHoras;
            cd.Precio = c.Precio;
            cd.Habilitado = c.Habilitado;
        }

        /// <summary>
        /// Elimina un curso junto con todos sus materiales, capítulos, asignaciones de profesores y matrículas de alumnos.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a eliminar.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado.</pre>
        /// <pos>El curso y todos sus registros dependientes quedan borrados de las tablas correspondientes.</pos>
        public void DeleteCurso(string codigoCurso)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                return;

            List<string> clavesMat = new List<string>();
            foreach (MaterialDato md in BD.TablaMateriales)
                if (md.CodigoCurso == codigoCurso) clavesMat.Add(md.Id);
            foreach (string clave in clavesMat) BD.TablaMateriales.Remove(clave);

            List<string> clavesCap = new List<string>();
            foreach (CapituloDato cd in BD.TablaCapitulos)
                if (cd.CodigoCurso == codigoCurso) clavesCap.Add(cd.Id);
            foreach (string clave in clavesCap) BD.TablaCapitulos.Remove(clave);

            List<string> clavesImp = new List<string>();
            foreach (ImparteDato imp in BD.TablaImparte)
                if (imp.CodigoCurso == codigoCurso) clavesImp.Add(imp.Id);
            foreach (string clave in clavesImp) BD.TablaImparte.Remove(clave);

            List<string> clavesMatric = new List<string>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
                if (mat.CodigoCurso == codigoCurso) clavesMatric.Add(mat.Id);
            foreach (string clave in clavesMatric) BD.TablaMatriculado.Remove(clave);

            if (BD.TablaCursos.Contains(codigoCurso))
                BD.TablaCursos.Remove(codigoCurso);
        }

        /// <summary>
        /// Obtiene el listado completo de todos los cursos almacenados en la base de datos.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias completas de Curso registradas (vacía si no hay ninguno).</pos>
        public List<Curso> ReadAllCursos()
        {
            List<Curso> lista = new List<Curso>();
            foreach (CursoDato cd in BD.TablaCursos)
                lista.Add(ReadCurso(cd.Id));
            return lista;
        }

        /// <summary>
        /// Registra la relación Imparte entre un profesor y un curso.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El profesor y el curso deben existir en sus respectivas tablas.</pre>
        /// <pos>Si no existía previamente, queda insertado el registro correspondiente en BD.TablaImparte.</pos>
        public void AsignarProfesorACurso(string loginProfesor, string codigoCurso)
        {
            string clave = ImparteDato.GenerarClave(loginProfesor, codigoCurso);
            if (!BD.TablaImparte.Contains(clave))
                BD.TablaImparte.Add(new ImparteDato(loginProfesor, codigoCurso));
        }

        /// <summary>
        /// Elimina la relación Imparte entre un profesor y un curso.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a desasignar.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>loginProfesor y codigoCurso deben estar inicializados.</pre>
        /// <pos>La relación entre el profesor y el curso queda eliminada de BD.TablaImparte.</pos>
        public void DesasignarProfesorDeCurso(string loginProfesor, string codigoCurso)
        {
            string clave = ImparteDato.GenerarClave(loginProfesor, codigoCurso);
            if (BD.TablaImparte.Contains(clave))
                BD.TablaImparte.Remove(clave);
        }

        /// <summary>
        /// Obtiene todos los cursos que imparte un profesor concreto.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor.</param>
        /// <pre>El parámetro loginProfesor debe estar inicializado.</pre>
        /// <pos>Devuelve la lista de cursos asociados al profesor en BD.TablaImparte.</pos>
        public List<Curso> ReadCursosDeProfesor(string loginProfesor)
        {
            List<Curso> lista = new List<Curso>();
            if (string.IsNullOrWhiteSpace(loginProfesor))
                return lista;

            foreach (ImparteDato imp in BD.TablaImparte)
            {
                if (imp.LoginProfesor == loginProfesor)
                {
                    Curso c = ReadCurso(imp.CodigoCurso);
                    if (c != null) lista.Add(c);
                }
            }
            return lista;
        }

        /// <summary>
        /// Registra la relación Matriculado entre un alumno y un curso.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El alumno y el curso deben existir en sus respectivas tablas.</pre>
        /// <pos>Si no existía previamente, queda insertado el registro correspondiente en BD.TablaMatriculado.</pos>
        public void MatricularAlumnoEnCurso(string codigoAlumno, string codigoCurso)
        {
            string clave = MatriculadoDato.GenerarClave(codigoAlumno, codigoCurso);
            if (!BD.TablaMatriculado.Contains(clave))
                BD.TablaMatriculado.Add(new MatriculadoDato(codigoAlumno, codigoCurso));
        }

        /// <summary>
        /// Elimina la matrícula de un alumno en un curso concreto.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>codigoAlumno y codigoCurso deben estar inicializados.</pre>
        /// <pos>La relación de matrícula queda eliminada de BD.TablaMatriculado.</pos>
        public void DesmatricularAlumnoDeCurso(string codigoAlumno, string codigoCurso)
        {
            string clave = MatriculadoDato.GenerarClave(codigoAlumno, codigoCurso);
            if (BD.TablaMatriculado.Contains(clave))
                BD.TablaMatriculado.Remove(clave);
        }

        /// <summary>
        /// Obtiene todos los cursos en los que está matriculado un alumno concreto.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>Devuelve la lista de cursos asociados al alumno en BD.TablaMatriculado.</pos>
        public List<Curso> ReadCursosDeAlumno(string codigoAlumno)
        {
            List<Curso> lista = new List<Curso>();
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                return lista;

            foreach (MatriculadoDato mat in BD.TablaMatriculado)
            {
                if (mat.CodigoAlumno == codigoAlumno)
                {
                    Curso c = ReadCurso(mat.CodigoCurso);
                    if (c != null) lista.Add(c);
                }
            }
            return lista;
        }

        /// <summary>
        /// Almacena un nuevo capítulo asociado a un curso junto con sus materiales iniciales si los tuviera.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso propietario del capítulo.</param>
        /// <param name="cap">Instancia de <see cref="Capitulo"/> a persistir.</param>
        /// <pre>codigoCurso debe estar inicializado y cap no debe ser null.</pre>
        /// <pos>El capítulo queda registrado en BD.TablaCapitulos junto con sus materiales asociados.</pos>
        public void CreateCapitulo(string codigoCurso, Capitulo cap)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (cap == null)
                throw new ArgumentNullException(nameof(cap));

            BD.TablaCapitulos.Add(transformadores.ACapituloDato(codigoCurso, cap));

            if (cap.Materiales != null)
            {
                foreach (Material m in cap.Materiales)
                    CreateMaterial(codigoCurso, cap.Numero, m);
            }
        }

        /// <summary>
        /// Recupera todos los capítulos pertenecientes a un curso junto con sus materiales didácticos.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso cuyos capítulos se desean consultar.</param>
        /// <pre>codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve una lista con los objetos <see cref="Capitulo"/> reconstruidos del curso.</pos>
        public List<Capitulo> ReadCapitulosDeCurso(string codigoCurso)
        {
            List<Capitulo> lista = new List<Capitulo>();
            if (string.IsNullOrWhiteSpace(codigoCurso))
                return lista;

            foreach (CapituloDato cd in BD.TablaCapitulos)
            {
                if (cd.CodigoCurso == codigoCurso)
                {
                    Capitulo cap = transformadores.ACapitulo(cd);
                    foreach (Material m in ReadMaterialesDeCapitulo(codigoCurso, cd.Numero))
                        cap.AgregarMaterial(m);
                    lista.Add(cap);
                }
            }
            return lista;
        }

        /// <summary>
        /// Actualiza el título de un capítulo existente en la tabla de capítulos.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso al que pertenece el capítulo.</param>
        /// <param name="cap">Instancia de <see cref="Capitulo"/> con los datos actualizados.</param>
        /// <pre>cap no debe ser null y el capítulo debe existir previamente en BD.TablaCapitulos.</pre>
        /// <pos>El título del capítulo queda actualizado en persistencia.</pos>
        public void UpdateCapitulo(string codigoCurso, Capitulo cap)
        {
            if (cap == null)
                throw new ArgumentNullException(nameof(cap));

            string clave = CapituloDato.GenerarClave(codigoCurso, cap.Numero);
            if (!BD.TablaCapitulos.Contains(clave))
                throw new InvalidOperationException("El capítulo no existe.");

            BD.TablaCapitulos[clave].Titulo = cap.Titulo;
        }

        /// <summary>
        /// Elimina un capítulo de un curso y borra en cascada todos sus materiales asociados.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo a eliminar.</param>
        /// <pre>codigoCurso debe estar inicializado y numeroCapitulo debe ser mayor que 0.</pre>
        /// <pos>El capítulo y sus materiales asociados quedan eliminados de las tablas de persistencia.</pos>
        public void DeleteCapitulo(string codigoCurso, int numeroCapitulo)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                return;

            List<string> clavesMat = new List<string>();
            foreach (MaterialDato md in BD.TablaMateriales)
            {
                if (md.CodigoCurso == codigoCurso && md.NumeroCapitulo == numeroCapitulo)
                    clavesMat.Add(md.Id);
            }
            foreach (string claveMat in clavesMat)
                BD.TablaMateriales.Remove(claveMat);

            string clave = CapituloDato.GenerarClave(codigoCurso, numeroCapitulo);
            if (BD.TablaCapitulos.Contains(clave))
                BD.TablaCapitulos.Remove(clave);
        }

        /// <summary>
        /// Registra un nuevo material didáctico dentro de un capítulo específico de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo destino.</param>
        /// <param name="m">Instancia de <see cref="Material"/> a almacenar.</param>
        /// <pre>codigoCurso debe estar inicializado, numeroCapitulo debe ser válido y m no debe ser null.</pre>
        /// <pos>El material queda añadido en BD.TablaMateriales con clave compuesta.</pos>
        public void CreateMaterial(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (m == null)
                throw new ArgumentNullException(nameof(m));

            BD.TablaMateriales.Add(transformadores.AMaterialDato(codigoCurso, numeroCapitulo, m));
        }

        /// <summary>
        /// Obtiene todos los materiales didácticos asociados a un capítulo concreto de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo a consultar.</param>
        /// <pre>codigoCurso debe estar inicializado y numeroCapitulo debe ser mayor que 0.</pre>
        /// <pos>Devuelve la lista de objetos <see cref="Material"/> pertenecientes al capítulo indicado.</pos>
        public List<Material> ReadMaterialesDeCapitulo(string codigoCurso, int numeroCapitulo)
        {
            List<Material> lista = new List<Material>();
            if (string.IsNullOrWhiteSpace(codigoCurso))
                return lista;

            foreach (MaterialDato md in BD.TablaMateriales)
            {
                if (md.CodigoCurso == codigoCurso && md.NumeroCapitulo == numeroCapitulo)
                    lista.Add(transformadores.AMaterial(md));
            }
            return lista;
        }

        /// <summary>
        /// Actualiza la descripción y el estado de disponibilidad de un material existente.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="m">Instancia de <see cref="Material"/> con los nuevos valores.</param>
        /// <pre>m no debe ser null y el material debe existir en BD.TablaMateriales.</pre>
        /// <pos>La descripción y disponibilidad del material quedan actualizadas en persistencia.</pos>
        public void UpdateMaterial(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (m == null)
                throw new ArgumentNullException(nameof(m));

            string clave = MaterialDato.GenerarClave(codigoCurso, numeroCapitulo, m.NombreArchivo);
            if (!BD.TablaMateriales.Contains(clave))
                throw new InvalidOperationException("El material no existe.");

            MaterialDato md = BD.TablaMateriales[clave];
            md.Descripcion = m.Descripcion;
            md.Disponible = m.Disponible;
        }

        /// <summary>
        /// Elimina un material didáctico concreto de un capítulo de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo propietario.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material a eliminar.</param>
        /// <pre>codigoCurso y nombreArchivo deben estar inicializados y numeroCapitulo debe ser válido.</pre>
        /// <pos>El registro del material queda eliminado de BD.TablaMateriales si existía.</pos>
        public void DeleteMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso) || string.IsNullOrWhiteSpace(nombreArchivo))
                return;

            string clave = MaterialDato.GenerarClave(codigoCurso, numeroCapitulo, nombreArchivo);
            if (BD.TablaMateriales.Contains(clave))
                BD.TablaMateriales.Remove(clave);
        }

        /// <summary>
        /// Recupera todos los profesores asignados a un curso concreto a partir de la relación Imparte.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve una lista con las instancias de Profesor que imparten el curso indicado.</pos>
        private List<Profesor> ReadProfesoresDeCurso(string codigoCurso)
        {
            List<Profesor> lista = new List<Profesor>();
            foreach (ImparteDato imp in BD.TablaImparte)
            {
                if (imp.CodigoCurso == codigoCurso)
                {
                    Profesor p = ReadEmpleado(imp.LoginProfesor) as Profesor;
                    if (p != null) lista.Add(p);
                }
            }
            return lista;
        }

        /// <summary>
        /// Recupera todos los alumnos matriculados en un curso concreto a partir de la relación Matriculado.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve una lista con las instancias de Alumno matriculadas en el curso indicado.</pos>
        private List<Alumno> ReadAlumnosDeCurso(string codigoCurso)
        {
            List<Alumno> lista = new List<Alumno>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
            {
                if (mat.CodigoCurso == codigoCurso)
                {
                    Alumno a = ReadAlumno(mat.CodigoAlumno);
                    if (a != null) lista.Add(a);
                }
            }
            return lista;
        }
    }
}

      