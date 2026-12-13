using System.Collections.Generic;
using MD;

namespace ILN
{
    /// <summary>
    /// Interfaz de Lógica de Negocio con las operaciones exclusivas del rol Gestor.
    /// </summary>
    public interface ILNG : ILNE
    {
        /// <summary>
        /// Da de alta a un nuevo profesor en el sistema.
        /// </summary>
        /// <param name="login">Identificador de acceso único para el nuevo profesor.</param>
        /// <param name="password">Contraseña asignada para el acceso del profesor.</param>
        /// <param name="nombre">Nombre completo del profesor.</param>
        /// <param name="nss">Número de la Seguridad Social único del profesor.</param>
        /// <param name="especialidad">Cadena de texto que describe la especialidad del profesor.</param>
        /// <pre>Ningún parámetro puede ser nulo o vacío, y ni el login ni el NSS pueden existir previamente en el sistema.</pre>
        /// <pos>El profesor queda registrado en el sistema y disponible para ser asignado a cursos.</pos>
        void darAltaProfesor(string login, string password, string nombre, string nss, string especialidad);

        /// <summary>
        /// Da de baja a un profesor existente en el sistema.
        /// </summary>
        /// <param name="loginProfesor">Identificador único del profesor al que se le dará de baja.</param>
        /// <pre>El profesor debe existir en el sistema y su baja no puede dejar ningún curso sin profesores asignados.</pre>
        /// <pos>El profesor es eliminado del sistema y desvinculado de los cursos que impartía.</pos>
        void darBajaProfesor(string loginProfesor);

        /// <summary>
        /// Consulta la información detallada de un profesor específico.
        /// </summary>
        /// <param name="loginProfesor">Identificador único del profesor a consultar.</param>
        /// <pre>El login del profesor debe estar inicializado.</pre>
        /// <pos>Retorna el objeto Profesor con sus datos (nombre, nss, especialidad), o null si no existe.</pos>
        Profesor consultarProfesor(string loginProfesor);

        /// <summary>
        /// Obtiene el listado completo de profesores dados de alta en el sistema.
        /// </summary>
        /// <pre>El gestor debe estar autenticado.</pre>
        /// <pos>Retorna una lista con todos los objetos Profesor registrados en el sistema.</pos>
        List<Profesor> obtenerTodosLosProfesores();

        /// <summary>
        /// Obtiene todos los cursos que imparte un profesor concreto.
        /// </summary>
        /// <param name="loginProfesor">Identificador único del profesor.</param>
        /// <pre>El profesor debe existir previamente en el sistema.</pre>
        /// <pos>Retorna una lista con todos los cursos asignados al profesor indicado.</pos>
        List<Curso> consultarCursosDeProfesor(string loginProfesor);

        /// <summary>
        /// Asigna un profesor dado de alta a un curso del que el gestor actual es responsable.
        /// </summary>
        /// <param name="loginProfesor">Identificador del profesor que impartirá el curso.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El profesor y el curso deben existir, el gestor actual debe ser el gestor responsable del curso y el profesor no debe estar ya asignado a dicho curso.</pre>
        /// <pos>El profesor queda vinculado como docente del curso y el cambio se persiste.</pos>
        void asignarProfesorACurso(string loginProfesor, string codigoCurso);

        /// <summary>
        /// Desasigna un profesor de un curso del que el gestor actual es responsable.
        /// </summary>
        /// <param name="loginProfesor">Identificador del profesor a desvincular.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El curso debe existir, el gestor actual debe ser su responsable, el profesor debe impartirlo y el curso debe mantener al menos otro profesor asignado.</pre>
        /// <pos>El profesor deja de estar asignado al curso y el cambio se persiste.</pos>
        void quitarProfesorDeCurso(string loginProfesor, string codigoCurso);

        /// <summary>
        /// Da de alta a un nuevo alumno en el sistema para que pueda ser matriculado posteriormente.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único y obligatorio del alumno.</param>
        /// <param name="nombre">Nombre completo del alumno.</param>
        /// <param name="dni">Documento Nacional de Identidad del alumno.</param>
        /// <pre>Ningún parámetro puede ser nulo o vacío, y ni el código de alumno ni el DNI deben estar registrados previamente.</pre>
        /// <pos>El alumno queda registrado en el sistema y disponible para matricularse en cursos.</pos>
        void darAltaAlumno(string codigoAlumno, string nombre, string dni);

        /// <summary>
        /// Da de baja a un alumno existente en el sistema.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a dar de baja.</param>
        /// <pre>El alumno debe existir previamente en el sistema.</pre>
        /// <pos>El alumno y sus matrículas asociadas son eliminados del sistema.</pos>
        void darBajaAlumno(string codigoAlumno);

        /// <summary>
        /// Obtiene el listado completo de alumnos dados de alta en el sistema.
        /// </summary>
        /// <pre>El gestor debe estar autenticado.</pre>
        /// <pos>Retorna una lista con todos los objetos Alumno registrados.</pos>
        List<Alumno> obtenerTodosLosAlumnos();

        /// <summary>
        /// Cancela la matrícula de un alumno en un curso determinado.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El alumno y el curso deben existir, el alumno debe estar matriculado en el curso y el gestor actual debe ser el gestor responsable del curso.</pre>
        /// <pos>El alumno queda desmatriculado del curso y el cambio se persiste.</pos>
        void desmatricularAlumno(string codigoAlumno, string codigoCurso);

        /// <summary>
        /// Da de alta un nuevo curso en el sistema bajo la responsabilidad del gestor actual y con un profesor inicial asignado.
        /// </summary>
        /// <param name="codigo">Código identificador único del curso.</param>
        /// <param name="titulo">Título descriptivo del curso.</param>
        /// <param name="numeroHoras">Número total de horas lectivas del curso (mayor que 0).</param>
        /// <param name="precio">Precio establecido para el curso (mayor o igual que 0).</param>
        /// <param name="loginProfesorInicial">Login del profesor dado de alta que se asignará inicialmente al curso.</param>
        /// <pre>El código del curso no debe existir previamente, el profesor inicial debe estar dado de alta, numeroHoras > 0 y precio >= 0.</pre>
        /// <pos>El curso queda registrado bajo la responsabilidad del gestor actual con el profesor inicial asignado.</pos>
        void darAltaCurso(string codigo, string titulo, int numeroHoras, double precio, string loginProfesorInicial);

        /// <summary>
        /// Da de baja un curso existente en el sistema.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a eliminar.</param>
        /// <pre>El curso debe existir en el sistema y el gestor actual debe ser su gestor responsable.</pre>
        /// <pos>El curso, sus capítulos, sus materiales y sus asociaciones son eliminados del sistema.</pos>
        void darBajaCurso(string codigoCurso);

        /// <summary>
        /// Habilita un curso para permitir su funcionamiento normal.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a habilitar.</param>
        /// <pre>El curso debe existir, estar deshabilitado y el gestor actual debe ser su gestor responsable.</pre>
        /// <pos>El estado de habilitación del curso pasa a true y se persiste.</pos>
        void habilitarCurso(string codigoCurso);

        /// <summary>
        /// Deshabilita un curso impidiendo temporalmente su actividad.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a deshabilitar.</param>
        /// <pre>El curso debe existir, estar habilitado y el gestor actual debe ser su gestor responsable.</pre>
        /// <pos>El estado de habilitación del curso pasa a false y se persiste.</pos>
        void deshabilitarCurso(string codigoCurso);

        /// <summary>
        /// Calcula la rentabilidad económica asociada a un curso específico.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El curso debe existir en el sistema.</pre>
        /// <pos>Retorna un valor double que representa la rentabilidad económica calculada del curso.</pos>
        double calcularRentabilidadCurso(string codigoCurso);
    
        void modificarProfesor(string loginProfesor, string nuevoNombre, string nuevaEspecialidad);
        void modificarAlumno(string codigoAlumno, string nuevoNombre);
}
}