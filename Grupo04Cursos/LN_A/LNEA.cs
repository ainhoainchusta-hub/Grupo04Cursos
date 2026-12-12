using System;
using System.Collections.Generic;
using MD;
using Persistencia;

namespace LN_A
{
    /// <summary>
    /// Lógica de negocio base para la gestión y consulta de alumnos accesible por cualquier empleado autenticado.
    /// </summary>
    public class LNEA
    {
        protected readonly IPersistencia persistencia;

        /// <summary>
        /// Inicializa el módulo de lógica de negocio de alumnos con la persistencia inyectada.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para operar contra la persistencia.</pos>
        public LNEA(IPersistencia persistencia)
        {
            if (persistencia == null)
                throw new ArgumentNullException(nameof(persistencia));

            this.persistencia = persistencia;
        }

        /// <summary>
        /// Consulta los datos personales de un alumno a partir de su código único obligatorio.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <pre>El codigoAlumno no debe ser nulo ni vacío.</pre>
        /// <pos>Devuelve el objeto Alumno correspondiente o null si no existe en el sistema.</pos>
        public Alumno ConsultarAlumno(string codigoAlumno)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno no puede estar vacío.", nameof(codigoAlumno));

            return persistencia.ReadAlumno(codigoAlumno);
        }

        /// <summary>
        /// Obtiene el listado de todos los cursos en los que está matriculado un alumno concreto.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <pre>El codigoAlumno no debe ser vacío y el alumno debe estar dado de alta en el sistema.</pre>
        /// <pos>Devuelve la lista de cursos en los que figura matriculado el alumno.</pos>
        public List<Curso> ConsultarCursosDeAlumno(string codigoAlumno)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno no puede estar vacío.", nameof(codigoAlumno));

            Alumno alumno = persistencia.ReadAlumno(codigoAlumno);
            if (alumno == null)
                throw new InvalidOperationException("No existe ningún alumno con el código indicado.");

            return persistencia.ReadCursosDeAlumno(codigoAlumno);
        }

        /// <summary>
        /// Matricula a un alumno previamente dado de alta en un curso determinado.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="empleado">Empleado autenticado que solicita la matriculación.</param>
        /// <pre>El alumno y el curso deben existir, el alumno no debe estar ya matriculado en el curso y el empleado debe tener permiso sobre ese curso.</pre>
        /// <pos>El alumno queda matriculado en el curso y la matrícula se guarda en la persistencia.</pos>
        public void MatricularAlumno(string codigoAlumno, string codigoCurso, Empleado empleado)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno no puede estar vacío.", nameof(codigoAlumno));
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado));

            Alumno alumno = persistencia.ReadAlumno(codigoAlumno);
            if (alumno == null)
                throw new InvalidOperationException("El alumno debe estar dado de alta en el sistema antes de matricularse.");

            Curso curso = persistencia.ReadCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            ValidarPermisoSobreCurso(curso, empleado);

            if (curso.EstaMatriculado(codigoAlumno))
                throw new InvalidOperationException("El alumno ya se encuentra matriculado en este curso.");

            curso.MatricularAlumno(alumno);
            if (!curso.Habilitado)
                throw new InvalidOperationException("No se puede matricular un alumno en un curso deshabilitado.");
            persistencia.MatricularAlumnoEnCurso(codigoAlumno, codigoCurso);
        }

        /// <summary>
        /// Comprueba si el empleado tiene permiso para gestionar matrículas en el curso indicado.
        /// </summary>
        /// <param name="curso">Curso sobre el que se realiza la operación.</param>
        /// <param name="empleado">Empleado que intenta realizar la operación.</param>
        /// <pre>curso y empleado no deben ser null.</pre>
        /// <pos>Finaliza normalmente si tiene permiso; de lo contrario lanza InvalidOperationException.</pos>
        protected virtual void ValidarPermisoSobreCurso(Curso curso, Empleado empleado)
        {
            bool esGestorResponsable = curso.EsGestorResponsable(empleado.Login);
            bool esProfesorDelCurso = curso.ImparteProfesor(empleado.Login);

            if (!esGestorResponsable && !esProfesorDelCurso)
                throw new InvalidOperationException("Solo el gestor responsable o un profesor del curso pueden matricular alumnos en él.");
        }
    }
}