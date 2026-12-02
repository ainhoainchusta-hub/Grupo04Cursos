using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ILN
{
    /// <summary>
    /// Interfaz base de la Lógica de Negocio con las operaciones comunes a todos los trabajadores del sistema.
    /// </summary>
    public interface ILNE
    {
        /// <summary>
        /// Obtiene el trabajador actualmente autenticado en la sesión.
        /// </summary>
        /// <pre>Debe haberse completado una autenticación válida previamente.</pre>
        /// <pos>Devuelve la instancia de Trabajador (Gestor o Profesor) activa en la sesión, o null si no hay sesión iniciada.</pos>
        Trabajador TrabajadorActual { get; }

        /// <summary>
        /// Valida las credenciales del usuario y devuelve el objeto correspondiente (Gestor o Profesor) para determinar sus permisos en la interfaz de presentación.
        /// </summary>
        /// <param name="login">Identificador único de acceso del trabajador en el sistema.</param>
        /// <param name="password">Contraseña de acceso asociada al trabajador.</param>
        /// <pre>El login y la contraseña deben estar inicializados y no ser vacíos.</pre>
        /// <pos>Establece la sesión activa y devuelve una instancia de Trabajador (Gestor o Profesor) si las credenciales son válidas; de lo contrario, lanza una excepción de autenticación.</pos>
        Trabajador autenticar(string login, string password);

        /// <summary>
        /// Devuelve el rol activo del trabajador autenticado en el sistema.
        /// </summary>
        /// <param name="login">Identificador único del trabajador cuyo rol se desea consultar.</param>
        /// <pre>El trabajador debe existir en el sistema.</pre>
        /// <pos>Retorna una cadena de texto indicando el rol ("Gestor" o "Profesor") correspondiente al trabajador.</pos>
        string obtenerRol(string login);

        /// <summary>
        /// Obtiene la información detallada de un curso concreto al que el trabajador tenga acceso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El código del curso debe estar inicializado. Si el trabajador es Profesor, debe impartir dicho curso.</pre>
        /// <pos>Devuelve el objeto Curso correspondiente o null si no existe; lanza InvalidOperationException si un profesor intenta acceder a un curso que no imparte.</pos>
        Curso consultarCurso(string codigoCurso);

        /// <summary>
        /// Obtiene el estado concreto de habilitación de un curso accesible por el trabajador.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a consultar.</param>
        /// <pre>El curso debe existir en el sistema y ser accesible por el trabajador actual.</pre>
        /// <pos>Retorna true si el curso está habilitado o false si está deshabilitado.</pos>
        bool obtenerEstadoCurso(string codigoCurso);

        /// <summary>
        /// Obtiene el listado de cursos visibles para el trabajador actual (todos los cursos para un Gestor; únicamente los que imparte para un Profesor).
        /// </summary>
        /// <pre>El trabajador debe estar autenticado en el sistema.</pre>
        /// <pos>Retorna una lista de objetos Curso accesibles según el rol del trabajador.</pos>
        List<Curso> obtenerCursos();

        /// <summary>
        /// Obtiene un listado filtrado de cursos ("listado de algunos cursos") a partir de un criterio definido mediante predicado.
        /// </summary>
        /// <param name="criterio">Predicado que evalúa qué cursos cumplen la condición de búsqueda.</param>
        /// <pre>El criterio no debe ser null y el trabajador debe estar autenticado.</pre>
        /// <pos>Retorna una lista con los cursos accesibles por el trabajador que cumplen el predicado indicado.</pos>
        List<Curso> filtrarCursos(Predicate<Curso> criterio);

        /// <summary>
        /// Matricula a un alumno previamente dado de alta en un curso determinado.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno a matricular.</param>
        /// <param name="codigoCurso">Código identificador único del curso en el que se matriculará.</param>
        /// <pre>Tanto el alumno como el curso deben existir en el sistema, el alumno no debe estar ya matriculado en ese curso y el trabajador actual debe ser el gestor responsable del curso o un profesor que lo imparte.</pre>
        /// <pos>El alumno queda oficialmente matriculado en el curso y el cambio se persiste.</pos>
        void matricularAlumno(string codigoAlumno, string codigoCurso);

        /// <summary>
        /// Consulta la información personal y los datos generales de un alumno.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno a consultar.</param>
        /// <pre>El código de alumno debe estar inicializado.</pre>
        /// <pos>Retorna la instancia de Alumno con sus datos correspondientes, o null si no existe.</pos>
        Alumno consultarAlumno(string codigoAlumno);

        /// <summary>
        /// Obtiene el listado de todos los cursos en los que un alumno se encuentra matriculado.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <pre>El alumno debe existir previamente en el sistema.</pre>
        /// <pos>Retorna una lista con los cursos en los que figura matriculado el alumno.</pos>
        List<Curso> consultarCursosDeAlumno(string codigoAlumno);

        /// <summary>
        /// Consulta los materiales de un curso que están marcados como disponibles para los alumnos.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El curso debe existir y ser accesible por el trabajador actual.</pre>
        /// <pos>Retorna una lista con los objetos Material del curso cuya propiedad Disponible es true.</pos>
        List<Material> consultarMaterialesDisponibles(string codigoCurso);
    }


}
