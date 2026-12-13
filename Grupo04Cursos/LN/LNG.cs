using System;
using System.Collections.Generic;
using ILN;
using LN_A;
using LN_C;
using LN_P;
using MD;
using Persistencia;

namespace LN
{
    /// <summary>
    /// Implementación de la Lógica de Negocio para el rol Gestor.
    /// Hereda las operaciones comunes de LNE y delega las operaciones exclusivas del gestor en LNGA, LNGP y LNGC.
    /// </summary>
    public class LNG : LNE, ILNG
    {
        private readonly LNGA lnGestorAlumno;
        private readonly LNGP lnGestorProfesor;
        private readonly LNGC lnGestorCurso;

        /// <summary>
        /// Obtiene el gestor autenticado en la sesión actual.
        /// </summary>
        /// <pre>La instancia debe haberse construido con un Gestor válido.</pre>
        /// <pos>Devuelve la instancia de Gestor correspondiente al trabajador actual.</pos>
        public Gestor GestorActual
        {
            get { return (Gestor)this.EmpleadoActual; }
        }

        /// <summary>
        /// Inicializa la lógica de negocio para un gestor autenticado.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <param name="gestor">Instancia del gestor que ha iniciado sesión.</param>
        /// <pre>persistencia y gestor no deben ser null.</pre>
        /// <pos>Quedan inicializados los módulos especializados LNGA, LNGP y LNGC asociados al gestor.</pos>
        public LNG(IPersistencia persistencia, Gestor gestor)
            : this(persistencia, gestor, new LNGA(persistencia), new LNGP(persistencia), new LNGC(persistencia))
        {
        }

        /// <summary>
        /// Constructor privado auxiliar que inicializa los servicios de negocio del gestor con una persistencia ya validada.
        /// </summary>
        /// <param name="persistencia">Instancia validada de <see cref="IPersistencia"/>.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>Inicializa las fachadas internas de lógica de negocio para alumnos, cursos y profesores.</pos>
        private LNG(IPersistencia persistencia, Gestor gestor, LNGA lnGA, LNGP lnGP, LNGC lnGC)
            : base(persistencia, gestor, lnGA, lnGP, lnGC)
        {
            if (gestor == null)
                throw new ArgumentNullException(nameof(gestor));

            this.lnGestorAlumno = lnGA;
            this.lnGestorProfesor = lnGP;
            this.lnGestorCurso = lnGC;
        }

        /// <summary>
        /// Da de alta un nuevo profesor en el sistema.
        /// </summary>
        /// <param name="login">Identificador único de acceso del profesor.</param>
        /// <param name="password">Contraseña de acceso del profesor.</param>
        /// <param name="nombre">Nombre completo del profesor.</param>
        /// <param name="nss">Número de la Seguridad Social único del profesor.</param>
        /// <param name="especialidad">Especialidad del profesor.</param>
        /// <pre>Ningún parámetro puede ser nulo o vacío, y ni el login ni el NSS pueden estar registrados previamente.</pre>
        /// <pos>El profesor queda registrado en el sistema y disponible para impartir cursos.</pos>
        public void darAltaProfesor(string login, string password, string nombre, string nss, string especialidad)
        {
            lnGestorProfesor.DarAltaProfesor(login, password, nombre, nss, especialidad);
        }

        /// <summary>
        /// Da de baja un profesor existente en el sistema.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor a eliminar.</param>
        /// <pre>El profesor debe existir y su baja no puede dejar ningún curso sin al menos un profesor asignado.</pre>
        /// <pos>El profesor queda eliminado del sistema.</pos>
        public void darBajaProfesor(string loginProfesor)
        {
            lnGestorProfesor.DarBajaProfesor(loginProfesor);
        }

        /// <summary>
        /// Consulta la información detallada de un profesor concreto.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor.</param>
        /// <pre>El loginProfesor no debe ser nulo ni vacío.</pre>
        /// <pos>Devuelve el objeto Profesor o null si no existe.</pos>
        public Profesor consultarProfesor(string loginProfesor)
        {
            return lnGestorProfesor.ConsultarProfesor(loginProfesor);
        }

        /// <summary>
        /// Obtiene el listado completo de profesores registrados en el sistema.
        /// </summary>
        /// <pre>El gestor debe estar autenticado.</pre>
        /// <pos>Devuelve una lista con todos los profesores dados de alta.</pos>
        public List<Profesor> obtenerTodosLosProfesores()
        {
            return lnGestorProfesor.ObtenerTodosLosProfesores();
        }

        /// <summary>
        /// Obtiene todos los cursos que imparte un profesor específico.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor.</param>
        /// <pre>El profesor debe existir en el sistema.</pre>
        /// <pos>Devuelve la lista de cursos asignados al profesor.</pos>
        public List<Curso> consultarCursosDeProfesor(string loginProfesor)
        {
            return lnGestorProfesor.ConsultarCursosDeProfesor(loginProfesor);
        }

        /// <summary>
        /// Asigna un profesor dado de alta a un curso del que el gestor actual es responsable.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a asignar.</param>
        /// <param name="codigoCurso">Código del curso.</param>
        /// <pre>El profesor y el curso deben existir, el gestor actual debe ser el responsable del curso y el profesor no debe estar ya asignado.</pre>
        /// <pos>El profesor queda vinculado al curso y el cambio se persiste.</pos>
        public void asignarProfesorACurso(string loginProfesor, string codigoCurso)
        {
            lnGestorProfesor.AsignarProfesorACurso(loginProfesor, codigoCurso, this.GestorActual);
        }

        /// <summary>
        /// Desasigna un profesor de un curso del que el gestor actual es responsable.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a desasignar.</param>
        /// <param name="codigoCurso">Código del curso.</param>
        /// <pre>El gestor actual debe ser el responsable del curso, el profesor debe impartirlo y debe quedar al menos otro profesor en el curso.</pre>
        /// <pos>El profesor queda desvinculado del curso y el cambio se persiste.</pos>
        public void quitarProfesorDeCurso(string loginProfesor, string codigoCurso)
        {
            lnGestorProfesor.QuitarProfesorDeCurso(loginProfesor, codigoCurso, this.GestorActual);
        }

        /// <summary>
        /// Da de alta un nuevo alumno en el sistema.
        /// </summary>
        /// <param name="codigoAlumno">Código único obligatorio del alumno.</param>
        /// <param name="nombre">Nombre completo del alumno.</param>
        /// <param name="dni">DNI del alumno.</param>
        /// <pre>Ningún parámetro puede ser nulo o vacío, y ni el codigoAlumno ni el DNI pueden existir previamente.</pre>
        /// <pos>El alumno queda registrado en el sistema.</pos>
        public void darAltaAlumno(string codigoAlumno, string nombre, string dni)
        {
            lnGestorAlumno.DarAltaAlumno(codigoAlumno, nombre, dni);
        }

        /// <summary>
        /// Da de baja un alumno existente en el sistema.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a dar de baja.</param>
        /// <pre>El alumno debe existir previamente en el sistema.</pre>
        /// <pos>El alumno y sus matrículas son eliminados del sistema.</pos>
        public void darBajaAlumno(string codigoAlumno)
        {
            lnGestorAlumno.DarBajaAlumno(codigoAlumno);
        }

        /// <summary>
        /// Obtiene el listado completo de alumnos dados de alta en el sistema.
        /// </summary>
        /// <pre>El gestor debe estar autenticado.</pre>
        /// <pos>Devuelve la lista con todos los alumnos registrados.</pos>
        public List<Alumno> obtenerTodosLosAlumnos()
        {
            return lnGestorAlumno.ObtenerTodosLosAlumnos();
        }

        /// <summary>
        /// Cancela la matrícula de un alumno en un curso del que el gestor actual es responsable.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <param name="codigoCurso">Código del curso.</param>
        /// <pre>El alumno debe estar matriculado en el curso y el gestor actual debe ser el responsable del curso.</pre>
        /// <pos>El alumno queda desmatriculado del curso y el cambio se persiste.</pos>
        public void desmatricularAlumno(string codigoAlumno, string codigoCurso)
        {
            lnGestorAlumno.DesmatricularAlumno(codigoAlumno, codigoCurso, this.GestorActual);
        }

        /// <summary>
        /// Da de alta un nuevo curso bajo la responsabilidad del gestor actual y con un profesor inicial.
        /// </summary>
        /// <param name="codigo">Código identificador único del curso.</param>
        /// <param name="titulo">Título del curso.</param>
        /// <param name="numeroHoras">Número de horas lectivas (mayor que 0).</param>
        /// <param name="precio">Precio del curso (mayor o igual que 0).</param>
        /// <param name="loginProfesorInicial">Login del profesor inicial asignado al curso.</param>
        /// <pre>El código no debe existir previamente, el profesor inicial debe estar dado de alta, numeroHoras > 0 y precio >= 0.</pre>
        /// <pos>El curso queda registrado bajo la responsabilidad del gestor actual con el profesor inicial asignado.</pos>
        public void darAltaCurso(string codigo, string titulo, int numeroHoras, double precio, string loginProfesorInicial)
        {
            lnGestorCurso.DarAltaCurso(codigo, titulo, numeroHoras, precio, loginProfesorInicial, this.GestorActual);
        }

        /// <summary>
        /// Da de baja un curso existente del que el gestor actual es responsable.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El curso debe existir y el gestor actual debe ser su gestor responsable.</pre>
        /// <pos>El curso, sus capítulos, materiales y relaciones asociadas son eliminados del sistema.</pos>
        public void darBajaCurso(string codigoCurso)
        {
            lnGestorCurso.DarBajaCurso(codigoCurso, this.GestorActual);
        }

        /// <summary>
        /// Habilita un curso del que el gestor actual es responsable.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El curso debe existir, estar deshabilitado y pertenecer al gestor actual.</pre>
        /// <pos>El curso pasa a estado habilitado y el cambio se persiste.</pos>
        public void habilitarCurso(string codigoCurso)
        {
            lnGestorCurso.HabilitarCurso(codigoCurso, this.GestorActual);
        }

        /// <summary>
        /// Deshabilita un curso del que el gestor actual es responsable.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El curso debe existir, estar habilitado y pertenecer al gestor actual.</pre>
        /// <pos>El curso pasa a estado deshabilitado y el cambio se persiste.</pos>
        public void deshabilitarCurso(string codigoCurso)
        {
            lnGestorCurso.DeshabilitarCurso(codigoCurso, this.GestorActual);
        }

        /// <summary>
        /// Calcula la rentabilidad económica de un curso concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El curso debe existir en el sistema.</pre>
        /// <pos>Devuelve el valor numérico de la rentabilidad calculada del curso.</pos>
        public double calcularRentabilidadCurso(string codigoCurso)
        {
            return lnGestorCurso.CalcularRentabilidadCurso(codigoCurso);
        }
    
        /// <summary>
        /// Modifica el nombre y la especialidad de un profesor existente en el sistema.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor a modificar.</param>
        /// <param name="nuevoNombre">Nuevo nombre completo del profesor.</param>
        /// <param name="nuevaEspecialidad">Nueva especialidad docente del profesor.</param>
        /// <pre>El gestor debe estar autenticado y los parámetros loginProfesor, nuevoNombre y nuevaEspecialidad no deben ser nulos ni vacíos.</pre>
        /// <pos>Actualiza los datos del profesor en la persistencia o lanza excepción si no existe.</pos>
        public void modificarProfesor(string loginProfesor, string nuevoNombre, string nuevaEspecialidad)
        {
            if (string.IsNullOrWhiteSpace(loginProfesor))
                throw new ArgumentException("El login del profesor no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nuevo nombre no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(nuevaEspecialidad))
                throw new ArgumentException("La nueva especialidad no puede estar vacía.");

            Empleado emp = persistencia.ReadEmpleado(loginProfesor);
            Profesor prof = emp as Profesor;
            if (prof == null)
                throw new InvalidOperationException("No existe ningún profesor con ese login.");

            prof.Nombre = nuevoNombre.Trim();
            prof.Especialidad = nuevaEspecialidad.Trim();
            persistencia.Update(prof);
        }

        /// <summary>
        /// Modifica el nombre de un alumno registrado en el sistema manteniendo su código y DNI.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno a modificar.</param>
        /// <param name="nuevoNombre">Nuevo nombre completo asignado al alumno.</param>
        /// <pre>El gestor debe estar autenticado y tanto codigoAlumno como nuevoNombre deben ser válidos y no vacíos.</pre>
        /// <pos>Actualiza el nombre del alumno en la persistencia o lanza excepción si no existe.</pos>
        public void modificarAlumno(string codigoAlumno, string nuevoNombre)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nuevo nombre no puede estar vacío.");

            Alumno alumno = persistencia.ReadAlumno(codigoAlumno);
            if (alumno == null)
                throw new InvalidOperationException("No existe ningún alumno con ese código.");

            Alumno actualizado = new Alumno(alumno.CodigoAlumno, nuevoNombre.Trim(), alumno.Dni);
            persistencia.Update(actualizado);
        }
}
}