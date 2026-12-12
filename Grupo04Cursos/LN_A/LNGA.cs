using System;
using System.Collections.Generic;
using MD;
using Persistencia;

namespace LN_A
{
    /// <summary>
    /// Lógica de negocio de alumnos específica para el rol Gestor.
    /// Permite dar altas, bajas, consultas globales y desmatriculaciones.
    /// </summary>
    public class LNGA : LNEA
    {
        /// <summary>
        /// Inicializa el módulo de alumnos para el rol Gestor.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para ejecutar operaciones de gestor sobre alumnos.</pos>
        public LNGA(IPersistencia persistencia) : base(persistencia)
        {
        }

        /// <summary>
        /// Da de alta a un nuevo alumno en el sistema.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único obligatorio del alumno.</param>
        /// <param name="nombre">Nombre completo del alumno.</param>
        /// <param name="dni">Documento Nacional de Identidad del alumno.</param>
        /// <pre>Ningún parámetro puede ser nulo o vacío, y ni el codigoAlumno ni el DNI pueden existir previamente.</pre>
        /// <pos>El alumno queda registrado en la persistencia y disponible para ser matriculado en cursos.</pos>
        public void DarAltaAlumno(string codigoAlumno, string nombre, string dni)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno es obligatorio.", nameof(codigoAlumno));
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del alumno es obligatorio.", nameof(nombre));
            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI del alumno es obligatorio.", nameof(dni));

            if (persistencia.ReadAlumno(codigoAlumno) != null)
                throw new InvalidOperationException("Ya existe un alumno registrado con ese código.");

            if (persistencia.ExisteAlumnoPorDni(dni))
                throw new InvalidOperationException("Ya existe un alumno registrado con ese DNI.");

            Alumno nuevoAlumno = new Alumno(codigoAlumno, nombre, dni);
            persistencia.Create(nuevoAlumno);
        }

        /// <summary>
        /// Da de baja a un alumno existente en el sistema junto con sus matrículas.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a dar de baja.</param>
        /// <pre>El codigoAlumno no debe estar vacío y el alumno debe existir previamente.</pre>
        /// <pos>El alumno y sus matrículas quedan eliminados de la persistencia.</pos>
        public void DarBajaAlumno(string codigoAlumno)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno no puede estar vacío.", nameof(codigoAlumno));

            if (persistencia.ReadAlumno(codigoAlumno) == null)
                throw new InvalidOperationException("No existe ningún alumno registrado con ese código.");

            persistencia.DeleteAlumno(codigoAlumno);
        }

        /// <summary>
        /// Obtiene el listado completo de todos los alumnos dados de alta en el sistema.
        /// </summary>
        /// <pre>La persistencia debe estar inicializada.</pre>
        /// <pos>Devuelve una lista con todos los alumnos registrados.</pos>
        public List<Alumno> ObtenerTodosLosAlumnos()
        {
            return persistencia.ReadAllAlumnos();
        }

        /// <summary>
        /// Cancela la matrícula de un alumno en un curso del que el gestor es responsable.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno.</param>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="gestor">Gestor autenticado que solicita la desmatriculación.</param>
        /// <pre>El alumno y el curso deben existir, el gestor debe ser el responsable del curso y el alumno debe estar matriculado en él.</pre>
        /// <pos>El alumno queda desmatriculado del curso y el cambio se persiste.</pos>
        public void DesmatricularAlumno(string codigoAlumno, string codigoCurso, Gestor gestor)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno no puede estar vacío.", nameof(codigoAlumno));
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (gestor == null)
                throw new ArgumentNullException(nameof(gestor));

            if (persistencia.ReadAlumno(codigoAlumno) == null)
                throw new InvalidOperationException("No existe ningún alumno registrado con el código indicado.");

            Curso curso = persistencia.ReadCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            ValidarPermisoSobreCurso(curso, gestor);

            if (!curso.EstaMatriculado(codigoAlumno))
                throw new InvalidOperationException("El alumno no está matriculado en este curso.");

            curso.DesmatricularAlumno(codigoAlumno);
            persistencia.DesmatricularAlumnoDeCurso(codigoAlumno, codigoCurso);
        }

        /// <summary>
        /// Verifica que el gestor sea el gestor responsable del curso.
        /// </summary>
        /// <param name="curso">Curso sobre el que se realiza la operación.</param>
        /// <param name="empleado">Empleado que solicita la operación.</param>
        /// <pre>curso y empleado no deben ser null.</pre>
        /// <pos>Finaliza normalmente si es el gestor responsable; lanza InvalidOperationException en caso contrario.</pos>
        protected override void ValidarPermisoSobreCurso(Curso curso, Empleado empleado)
        {
            if (!curso.EsGestorResponsable(empleado.Login))
                throw new InvalidOperationException("Solo el gestor responsable del curso puede gestionar sus matrículas.");
        }
    }
}