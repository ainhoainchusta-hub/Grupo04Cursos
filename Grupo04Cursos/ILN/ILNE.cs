using System;
using System.Collections.Generic;
using MD;

namespace ILN
{
    /// <summary>
    /// Interfaz base de la Lógica de Negocio con las operaciones comunes a todos los empleados del sistema.
    /// </summary>
    public interface ILNE
    {
        /// <summary>
        /// Obtiene el empleado actualmente autenticado en la sesión.
        /// </summary>
        /// <pre>Debe haberse completado una autenticación válida previamente.</pre>
        /// <pos>Devuelve la instancia de Empleado (Gestor o Profesor) activa en la sesión, o null si no hay sesión iniciada.</pos>
        Empleado EmpleadoActual { get; }

        /// <summary>
        /// Valida las credenciales del usuario y devuelve el objeto correspondiente (Gestor o Profesor) para determinar sus permisos en la interfaz de presentación.
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado en el sistema.</param>
        /// <param name="password">Contraseña de acceso asociada al empleado.</param>
        /// <pre>El login y la contraseña deben estar inicializados y no ser vacíos.</pre>
        /// <pos>Establece la sesión activa y devuelve una instancia de Empleado (Gestor o Profesor) si las credenciales son válidas; de lo contrario, lanza una excepción de autenticación.</pos>
        Empleado autenticar(string login, string password);

        /// <summary>
        /// Devuelve el rol activo del empleado autenticado en el sistema.
        /// </summary>
        /// <param name="login">Identificador único del empleado cuyo rol se desea consultar.</param>
        /// <pre>El empleado debe existir en el sistema.</pre>
        /// <pos>Retorna una cadena de texto indicando el rol ("Gestor" o "Profesor") correspondiente al empleado.</pos>
        string obtenerRol(string login);

        /// <summary>
        /// Obtiene la información detallada de un curso concreto al que el empleado tenga acceso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El código del curso debe estar inicializado. Si el empleado es Profesor, debe impartir dicho curso.</pre>
        /// <pos>Devuelve el objeto Curso correspondiente o null si no existe; lanza InvalidOperationException si un profesor intenta acceder a un curso que no imparte.</pos>
        Curso consultarCurso(string codigoCurso);

        /// <summary>
        /// Obtiene el estado concreto de habilitación de un curso accesible por el empleado.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a consultar.</param>
        /// <pre>El curso debe existir en el sistema y ser accesible por el empleado actual.</pre>
        /// <pos>Retorna true si el curso está habilitado o false si está deshabilitado.</pos>
        bool obtenerEstadoCurso(string codigoCurso);

        /// <summary>
        /// Obtiene el listado de cursos visibles para el empleado actual (todos los cursos para un Gestor; únicamente los que imparte para un Profesor).
        /// </summary>
        /// <pre>El empleado debe estar autenticado en el sistema.</pre>
        /// <pos>Retorna una lista de objetos Curso accesibles según el rol del empleado.</pos>
        List<Curso> obtenerCursos();

        /// <summary>
        /// Obtiene un listado filtrado de cursos a partir de un criterio definido mediante predicado.
        /// </summary>
        /// <param name="criterio">Predicado que evalúa qué cursos cumplen la condición de búsqueda.</param>
        /// <pre>El criterio no debe ser null y el empleado debe estar autenticado.</pre>
        /// <pos>Retorna una lista con los cursos accesibles por el empleado que cumplen el predicado indicado.</pos>
        List<Curso> filtrarCursos(Predicate<Curso> criterio);

        /// <summary>
        /// Matricula a un alumno previamente dado de alta en un curso determinado.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno a matricular.</param>
        /// <param name="codigoCurso">Código identificador único del curso en el que se matriculará.</param>
        /// <pre>Tanto el alumno como el curso deben existir en el sistema, el alumno no debe estar ya matriculado en ese curso y el empleado actual debe ser el gestor responsable del curso o un profesor que lo imparte.</pre>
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
        /// <pre>El curso debe existir y ser accesible por el empleado actual.</pre>
        /// <pos>Retorna una lista con los objetos Material del curso cuya propiedad Disponible es true.</pos>
        List<Material> consultarMaterialesDisponibles(string codigoCurso);
    }
}