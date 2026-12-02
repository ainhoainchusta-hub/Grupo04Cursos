using System;
using System.Collections.Generic;
using CapaPersistencia;
using ILN;
using LN_A;
using LN_C;
using LN_P;
using MD;

namespace LN
{
    /// <summary>
    /// Implementación base de la Lógica de Negocio para cualquier trabajador del sistema (Empleado).
    /// Coordina y delega las operaciones comunes en los módulos LNEA, LNEP y LNEC.
    /// </summary>
    public class LNE : ILNE
    {
        protected readonly IPersistencia persistencia;
        protected readonly LNEA lnAlumno;
        protected readonly LNEP lnProfesor;
        protected readonly LNEC lnCurso;

        /// <summary>
        /// Obtiene el trabajador actualmente autenticado en la sesión.
        /// </summary>
        /// <pre>Debe haberse completado una autenticación válida o haberse inyectado en el constructor.</pre>
        /// <pos>Devuelve la instancia de Trabajador activa, o null si aún no se ha iniciado sesión.</pos>
        public Trabajador TrabajadorActual { get; protected set; }

        /// <summary>
        /// Inicializa una instancia de LNE para realizar la autenticación y operaciones comunes.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia inyectada.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>Quedan inicializados los módulos base LNEA, LNEP y LNEC sin sesión activa.</pos>
        public LNE(IPersistencia persistencia)
            : this(persistencia, null, new LNEA(persistencia), new LNEP(persistencia), new LNEC(persistencia))
        {
        }

        /// <summary>
        /// Constructor protegido utilizado por las subclases LNG y LNP para inyectar sus módulos especializados y el trabajador autenticado.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <param name="trabajadorActual">Trabajador autenticado en la sesión (puede ser null antes del login).</param>
        /// <param name="lnAlumno">Módulo de lógica de negocio de alumnos (LNEA, LNGA o LNPA).</param>
        /// <param name="lnProfesor">Módulo de lógica de negocio de profesores/trabajadores (LNEP, LNGP o LNPP).</param>
        /// <param name="lnCurso">Módulo de lógica de negocio de cursos (LNEC, LNGC o LNPC).</param>
        /// <pre>persistencia, lnAlumno, lnProfesor y lnCurso no deben ser null.</pre>
        /// <pos>La instancia queda configurada con sus módulos correspondientes y la sesión del trabajador.</pos>
        protected LNE(IPersistencia persistencia, Trabajador trabajadorActual, LNEA lnAlumno, LNEP lnProfesor, LNEC lnCurso)
        {
            if (persistencia == null)
                throw new ArgumentNullException(nameof(persistencia));
            if (lnAlumno == null)
                throw new ArgumentNullException(nameof(lnAlumno));
            if (lnProfesor == null)
                throw new ArgumentNullException(nameof(lnProfesor));
            if (lnCurso == null)
                throw new ArgumentNullException(nameof(lnCurso));

            this.persistencia = persistencia;
            this.TrabajadorActual = trabajadorActual;
            this.lnAlumno = lnAlumno;
            this.lnProfesor = lnProfesor;
            this.lnCurso = lnCurso;
        }

        /// <summary>
        /// Valida las credenciales del trabajador y establece la sesión activa.
        /// </summary>
        /// <param name="login">Identificador único de acceso del trabajador.</param>
        /// <param name="password">Contraseña de acceso asociada al trabajador.</param>
        /// <pre>El login y la contraseña no deben ser nulos ni vacíos.</pre>
        /// <pos>Asigna TrabajadorActual y devuelve la instancia de Gestor o Profesor; si las credenciales no son válidas, lanza InvalidOperationException.</pos>
        public Trabajador autenticar(string login, string password)
        {
            Trabajador trabajador = lnProfesor.Autenticar(login, password);
            this.TrabajadorActual = trabajador;
            return trabajador;
        }

        /// <summary>
        /// Devuelve el rol correspondiente al trabajador indicado por su login.
        /// </summary>
        /// <param name="login">Identificador único del trabajador.</param>
        /// <pre>El login no debe ser nulo ni vacío y el trabajador debe existir en el sistema.</pre>
        /// <pos>Retorna "Gestor" o "Profesor" según el tipo de trabajador.</pos>
        public string obtenerRol(string login)
        {
            return lnProfesor.ObtenerRol(login);
        }

        /// <summary>
        /// Obtiene la información detallada de un curso accesible por el trabajador actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>Debe existir una sesión activa y codigoCurso no debe ser vacío.</pre>
        /// <pos>Devuelve el objeto Curso o null si no existe; lanza InvalidOperationException si un profesor intenta consultar un curso que no imparte.</pos>
        public Curso consultarCurso(string codigoCurso)
        {
            ValidarSesionActiva();
            return lnCurso.ConsultarCurso(codigoCurso, this.TrabajadorActual);
        }

        /// <summary>
        /// Obtiene el estado de habilitación de un curso accesible por el trabajador actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>Debe existir sesión activa y el curso debe existir y ser accesible.</pre>
        /// <pos>Devuelve true si el curso está habilitado o false si está deshabilitado.</pos>
        public bool obtenerEstadoCurso(string codigoCurso)
        {
            ValidarSesionActiva();
            return lnCurso.ObtenerEstadoCurso(codigoCurso, this.TrabajadorActual);
        }

        /// <summary>
        /// Obtiene el listado de cursos visibles para el trabajador actual según su rol.
        /// </summary>
        /// <pre>Debe existir una sesión activa.</pre>
        /// <pos>Devuelve todos los cursos si es Gestor, o únicamente los que imparte si es Profesor.</pos>
        public List<Curso> obtenerCursos()
        {
            ValidarSesionActiva();
            return lnCurso.ObtenerCursos(this.TrabajadorActual);
        }

        /// <summary>
        /// Filtra los cursos accesibles por el trabajador actual aplicando un predicado.
        /// </summary>
        /// <param name="criterio">Predicado que define la condición de filtrado.</param>
        /// <pre>Debe existir sesión activa y el criterio no debe ser null.</pre>
        /// <pos>Devuelve una lista con los cursos accesibles que cumplen el predicado.</pos>
        public List<Curso> filtrarCursos(Predicate<Curso> criterio)
        {
            ValidarSesionActiva();
            return lnCurso.FiltrarCursos(criterio, this.TrabajadorActual);
        }

        /// <summary>
        /// Matricula a un alumno previamente registrado en un curso determinado.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único obligatorio del alumno.</param>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>Debe existir sesión activa, el alumno y el curso deben existir, y el trabajador actual debe tener permiso sobre ese curso.</pre>
        /// <pos>El alumno queda matriculado en el curso y el cambio se persiste.</pos>
        public void matricularAlumno(string codigoAlumno, string codigoCurso)
        {
            ValidarSesionActiva();
            lnAlumno.MatricularAlumno(codigoAlumno, codigoCurso, this.TrabajadorActual);
        }

        /// <summary>
        /// Consulta los datos personales de un alumno registrado en el sistema.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <pre>Debe existir sesión activa y codigoAlumno no debe ser vacío.</pre>
        /// <pos>Devuelve el objeto Alumno correspondiente o null si no existe.</pos>
        public Alumno consultarAlumno(string codigoAlumno)
        {
            ValidarSesionActiva();
            return lnAlumno.ConsultarAlumno(codigoAlumno);
        }

        /// <summary>
        /// Obtiene todos los cursos en los que se encuentra matriculado un alumno concreto.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <pre>Debe existir sesión activa y el alumno debe estar registrado.</pre>
        /// <pos>Devuelve la lista de cursos en los que el alumno está matriculado.</pos>
        public List<Curso> consultarCursosDeAlumno(string codigoAlumno)
        {
            ValidarSesionActiva();
            return lnAlumno.ConsultarCursosDeAlumno(codigoAlumno);
        }

        /// <summary>
        /// Obtiene los materiales disponibles para alumnos de un curso accesible por el trabajador actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>Debe existir sesión activa y el curso debe existir y ser accesible.</pre>
        /// <pos>Devuelve la lista de objetos Material del curso cuya propiedad Disponible es true.</pos>
        public List<Material> consultarMaterialesDisponibles(string codigoCurso)
        {
            ValidarSesionActiva();
            return lnCurso.ConsultarMaterialesDisponibles(codigoCurso, this.TrabajadorActual);
        }

        protected void ValidarSesionActiva()
        {
            if (this.TrabajadorActual == null)
                throw new InvalidOperationException("No hay ningún trabajador autenticado en la sesión.");
        }
    }
}


