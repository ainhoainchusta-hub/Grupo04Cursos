using System;
using System.Collections.Generic;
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
        /// Inserta un nuevo empleado (Gestor o Profesor) en la tabla de trabajadores.
        /// </summary>
        /// <param name="e">Instancia de Empleado del modelo de dominio a almacenar.</param>
        /// <pre>El parámetro e no debe ser null y su Login no debe existir previamente en BD.TablaTrabajadores.</pre>
        /// <pos>El empleado queda transformado a TrabajadorDato y almacenado en BD.TablaTrabajadores.</pos>
        public void Create(Empleado e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            BD.TablaTrabajadores.Add(transformadores.ATrabajadorDato(e));
        }

        /// <summary>
        /// Recupera un empleado a partir de su identificador único de acceso (login).
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado.</param>
        /// <pre>El parámetro login debe estar inicializado.</pre>
        /// <pos>Devuelve la instancia de Gestor o Profesor correspondiente si existe; en caso contrario, devuelve null.</pos>
        public Empleado ReadEmpleado(string login)
        {
            if (!BD.TablaTrabajadores.Contains(login))
                return null;
            return transformadores.ATrabajador(BD.TablaTrabajadores[login]);
        }

        /// <summary>
        /// Comprueba si existe algún profesor registrado con el Número de la Seguridad Social indicado.
        /// </summary>
        /// <param name="nss">Número de la Seguridad Social a buscar.</param>
        /// <pre>El parámetro nss debe estar inicializado.</pre>
        /// <pos>Devuelve true si existe un profesor con ese NSS en BD.TablaTrabajadores; false en caso contrario.</pos>
        public bool ExisteProfesorPorNss(string nss)
        {
            foreach (TrabajadorDato td in BD.TablaTrabajadores)
            {
                ProfesorDato pd = td as ProfesorDato;
                if (pd != null && pd.Nss == nss)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Actualiza los datos modificables de un empleado existente en la base de datos.
        /// </summary>
        /// <param name="e">Instancia de Empleado con los datos actualizados.</param>
        /// <pre>El parámetro e no debe ser null y debe existir previamente un registro con e.Login en BD.TablaTrabajadores.</pre>
        /// <pos>El nombre, la contraseña y, si es Profesor, la especialidad quedan actualizados en BD.TablaTrabajadores.</pos>
        public void Update(Empleado e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            if (!BD.TablaTrabajadores.Contains(e.Login))
                throw new InvalidOperationException("El empleado no existe.");

            TrabajadorDato td = BD.TablaTrabajadores[e.Login];
            td.Nombre = e.Nombre;
            td.Psw = e.Contrasena;

            if (td is ProfesorDato && e is Profesor)
                ((ProfesorDato)td).Especialidad = ((Profesor)e).Especialidad;
        }

        /// <summary>
        /// Elimina un empleado y todas sus asignaciones de impartición de cursos de la base de datos.
        /// </summary>
        /// <param name="login">Identificador único del empleado a eliminar.</param>
        /// <pre>El parámetro login debe estar inicializado.</pre>
        /// <pos>El empleado es eliminado de BD.TablaTrabajadores y sus registros asociados son eliminados de BD.TablaImparte.</pos>
        public void DeleteEmpleado(string login)
        {
            List<string> clavesImparte = new List<string>();
            foreach (ImparteDato imp in BD.TablaImparte)
            {
                if (imp.LoginProfesor == login)
                    clavesImparte.Add(imp.Id);
            }
            foreach (string clave in clavesImparte)
                BD.TablaImparte.Remove(clave);

            BD.TablaTrabajadores.Remove(login);
        }

        /// <summary>
        /// Obtiene el listado completo de todos los profesores almacenados en la base de datos.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias de Profesor existentes (vacía si no hay ninguno).</pos>
        public List<Profesor> ReadAllProfesores()
        {
            List<Profesor> lista = new List<Profesor>();
            foreach (TrabajadorDato td in BD.TablaTrabajadores)
            {
                if (td is ProfesorDato)
                    lista.Add((Profesor)transformadores.ATrabajador(td));
            }
            return lista;
        }

        /// <summary>
        /// Inserta un nuevo alumno en la tabla de alumnos.
        /// </summary>
        /// <param name="a">Instancia de Alumno del modelo de dominio que se desea almacenar.</param>
        /// <pre>El parámetro a no debe ser null y su CodigoAlumno no debe existir previamente en BD.TablaAlumno.</pre>
        /// <pos>El alumno queda transformado a AlumnoDato y almacenado en BD.TablaAlumno.</pos>
        public void Create(Alumno a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            BD.TablaAlumno.Add(transformadores.AAlumnoDato(a));
        }

        /// <summary>
        /// Recupera un alumno a partir de su código identificador único obligatorio.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>Devuelve la instancia de Alumno correspondiente si existe; en caso contrario, devuelve null.</pos>
        public Alumno ReadAlumno(string codigoAlumno)
        {
            if (!BD.TablaAlumno.Contains(codigoAlumno))
                return null;
            return transformadores.AAlumno(BD.TablaAlumno[codigoAlumno]);
        }

        /// <summary>
        /// Comprueba si existe algún alumno registrado con el DNI indicado.
        /// </summary>
        /// <param name="dni">Documento Nacional de Identidad a buscar.</param>
        /// <pre>El parámetro dni debe estar inicializado.</pre>
        /// <pos>Devuelve true si existe un alumno con ese DNI en BD.TablaAlumno; false en caso contrario.</pos>
        public bool ExisteAlumnoPorDni(string dni)
        {
            foreach (AlumnoDato ad in BD.TablaAlumno)
            {
                if (ad.Dni == dni)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Actualiza los datos de un alumno existente en la base de datos.
        /// </summary>
        /// <param name="a">Instancia de Alumno con los datos modificados.</param>
        /// <pre>El parámetro a no debe ser null y debe existir previamente un registro con a.CodigoAlumno en BD.TablaAlumno.</pre>
        /// <pos>El nombre y el DNI del alumno quedan actualizados en BD.TablaAlumno.</pos>
        public void Update(Alumno a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (!BD.TablaAlumno.Contains(a.CodigoAlumno))
                throw new InvalidOperationException("El alumno no existe.");

            AlumnoDato ad = BD.TablaAlumno[a.CodigoAlumno];
            ad.Nombre = a.Nombre;
            ad.Dni = a.Dni;
        }

        /// <summary>
        /// Elimina un alumno y todas sus matrículas asociadas de la base de datos.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a eliminar.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>El alumno queda eliminado de BD.TablaAlumno y sus matrículas son eliminadas de BD.TablaMatriculado.</pos>
        public void DeleteAlumno(string codigoAlumno)
        {
            List<string> clavesMatricula = new List<string>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
            {
                if (mat.CodigoAlumno == codigoAlumno)
                    clavesMatricula.Add(mat.Id);
            }
            foreach (string clave in clavesMatricula)
                BD.TablaMatriculado.Remove(clave);

            BD.TablaAlumno.Remove(codigoAlumno);
        }

        /// <summary>
        /// Obtiene el listado completo de todos los alumnos registrados en la base de datos.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias de Alumno almacenadas (vacía si no hay ninguno).</pos>
        public List<Alumno> ReadAllAlumnos()
        {
            List<Alumno> lista = new List<Alumno>();
            foreach (AlumnoDato ad in BD.TablaAlumno)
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
            if (!BD.TablaCursos.Contains(codigoCurso))
                return null;

            CursoDato cd = BD.TablaCursos[codigoCurso];
            Gestor gestor = ReadEmpleado(cd.IdGestor) as Gestor;
            List<Profesor> profesores = ReadProfesoresDeCurso(codigoCurso);

            if (gestor == null || profesores.Count == 0)
                throw new InvalidOperationException("Inconsistencia de datos: el curso no tiene gestor o profesor inicial.");

            Curso curso = new Curso(cd.Id, cd.Titulo, cd.NumeroHoras, Convert.ToDouble(cd.Precio), gestor, profesores[0]);

            for (int i = 1; i < profesores.Count; i++)
                curso.AsignarProfesor(profesores[i]);

            if (cd.Habilitado && !curso.Habilitado)
                curso.Habilitar(gestor);
            else if (!cd.Habilitado && curso.Habilitado)
                curso.Deshabilitar(gestor);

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
            cd.Precio = Convert.ToDecimal(c.Precio);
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
        /// Inserta un nuevo capítulo asociado a un curso en la tabla de capítulos.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="cap">Instancia de Capitulo que se desea almacenar.</param>
        /// <pre>El curso debe existir, cap no debe ser null y la clave compuesta (codigoCurso#cap.Numero) no debe existir en BD.TablaCapitulos.</pre>
        /// <pos>El capítulo queda transformado a CapituloDato y almacenado en BD.TablaCapitulos.</pos>
        public void CreateCapitulo(string codigoCurso, Capitulo cap)
        {
            if (cap == null) throw new ArgumentNullException(nameof(cap));
            BD.TablaCapitulos.Add(transformadores.ACapituloDato(codigoCurso, cap));
        }

        /// <summary>
        /// Recupera todos los capítulos de un curso ordenados por su número, incluyendo sus materiales asociados.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve la lista ordenada de objetos Capitulo pertenecientes al curso con sus materiales cargados.</pos>
        public List<Capitulo> ReadCapitulosDeCurso(string codigoCurso)
        {
            List<Capitulo> lista = new List<Capitulo>();
            foreach (CapituloDato cd in BD.TablaCapitulos)
            {
                if (cd.CodigoCurso == codigoCurso)
                {
                    Capitulo cap = transformadores.ACapitulo(cd);
                    foreach (Material m in ReadMaterialesDeCapitulo(codigoCurso, cap.Numero))
                        cap.AgregarMaterial(m);
                    lista.Add(cap);
                }
            }
            lista.Sort();
            return lista;
        }

        /// <summary>
        /// Actualiza el título de un capítulo existente perteneciente a un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="cap">Instancia de Capitulo con los datos actualizados.</param>
        /// <pre>cap no debe ser null y el capítulo debe existir previamente en BD.TablaCapitulos.</pre>
        /// <pos>El título del capítulo queda actualizado en BD.TablaCapitulos.</pos>
        public void UpdateCapitulo(string codigoCurso, Capitulo cap)
        {
            if (cap == null) throw new ArgumentNullException(nameof(cap));
            string clave = CapituloDato.GenerarClave(codigoCurso, cap.Numero);
            if (!BD.TablaCapitulos.Contains(clave))
                throw new InvalidOperationException("El capítulo no existe.");

            BD.TablaCapitulos[clave].Titulo = cap.Titulo;
        }

        /// <summary>
        /// Elimina un capítulo y todos sus materiales asociados de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="numeroCapitulo">Número identificador del capítulo a eliminar.</param>
        /// <pre>codigoCurso debe estar inicializado y numeroCapitulo debe corresponder al capítulo a borrar.</pre>
        /// <pos>El capítulo queda eliminado de BD.TablaCapitulos y sus materiales asociados de BD.TablaMateriales.</pos>
        public void DeleteCapitulo(string codigoCurso, int numeroCapitulo)
        {
            List<string> clavesMat = new List<string>();
            foreach (MaterialDato md in BD.TablaMateriales)
            {
                if (md.CodigoCurso == codigoCurso && md.NumeroCapitulo == numeroCapitulo)
                    clavesMat.Add(md.Id);
            }
            foreach (string clave in clavesMat)
                BD.TablaMateriales.Remove(clave);

            string claveCap = CapituloDato.GenerarClave(codigoCurso, numeroCapitulo);
            BD.TablaCapitulos.Remove(claveCap);
        }

        /// <summary>
        /// Inserta un nuevo material didáctico asociado a un capítulo de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="numeroCapitulo">Número del capítulo destino.</param>
        /// <param name="m">Instancia de Material a almacenar.</param>
        /// <pre>El capítulo debe existir, m no debe ser null y la clave compuesta (codigoCurso#numeroCapitulo#m.NombreArchivo) no debe existir previamente.</pre>
        /// <pos>El material queda transformado a MaterialDato y almacenado en BD.TablaMateriales.</pos>
        public void CreateMaterial(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            BD.TablaMateriales.Add(transformadores.AMaterialDato(codigoCurso, numeroCapitulo, m));
        }

        /// <summary>
        /// Recupera todos los materiales asociados a un capítulo concreto de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <pre>codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve la lista de objetos Material pertenecientes al capítulo indicado.</pos>
        public List<Material> ReadMaterialesDeCapitulo(string codigoCurso, int numeroCapitulo)
        {
            List<Material> lista = new List<Material>();
            foreach (MaterialDato md in BD.TablaMateriales)
            {
                if (md.CodigoCurso == codigoCurso && md.NumeroCapitulo == numeroCapitulo)
                    lista.Add(transformadores.AMaterial(md));
            }
            return lista;
        }

        /// <summary>
        /// Actualiza los atributos de un material existente identificado por su clave compuesta.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el material.</param>
        /// <param name="numeroCapitulo">Número del capítulo al que pertenece el material.</param>
        /// <param name="m">Instancia de Material con los datos modificados.</param>
        /// <pre>m no debe ser null y el material debe existir previamente en BD.TablaMateriales.</pre>
        /// <pos>La descripción, la disponibilidad y el formato del material quedan actualizados en BD.TablaMateriales.</pos>
        public void UpdateMaterial(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            string clave = MaterialDato.GenerarClave(codigoCurso, numeroCapitulo, m.NombreArchivo);
            if (!BD.TablaMateriales.Contains(clave))
                throw new InvalidOperationException("El material no existe.");

            MaterialDato md = BD.TablaMateriales[clave];
            md.Descripcion = m.Descripcion;
            md.Disponible = m.Disponible;
            md.Formato = m.Formato;
        }

        /// <summary>
        /// Elimina un material didáctico de un capítulo mediante su clave compuesta.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el material.</param>
        /// <param name="numeroCapitulo">Número del capítulo al que pertenece el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material a eliminar.</param>
        /// <pre>codigoCurso y nombreArchivo deben estar inicializados.</pre>
        /// <pos>El material queda eliminado de BD.TablaMateriales.</pos>
        public void DeleteMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo)
        {
            string clave = MaterialDato.GenerarClave(codigoCurso, numeroCapitulo, nombreArchivo);
            BD.TablaMateriales.Remove(clave);
        }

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