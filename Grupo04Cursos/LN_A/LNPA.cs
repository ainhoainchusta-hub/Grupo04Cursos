using System;
using System.Collections.Generic;
using MD;
using Persistencia;

namespace LN_A
{
    /// <summary>
    /// Lógica de negocio de alumnos específica para el rol Profesor.
    /// Restringe las operaciones de matrícula y consulta de alumnado a los cursos que imparte el profesor.
    /// </summary>
    public class LNPA : LNEA
    {
        /// <summary>
        /// Inicializa el módulo de alumnos para el rol Profesor.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para ejecutar operaciones de profesor sobre alumnos.</pos>
        public LNPA(IPersistencia persistencia) : base(persistencia)
        {
        }

        /// <summary>
        /// Obtiene el listado de alumnos matriculados en un curso impartido por el profesor.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="profesor">Profesor autenticado que solicita la consulta.</param>
        /// <pre>El curso debe existir y debe ser impartido por el profesor indicado.</pre>
        /// <pos>Devuelve una lista con los alumnos matriculados en el curso.</pos>
        public List<Alumno> ConsultarAlumnosDeCurso(string codigoCurso, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (profesor == null)
                throw new ArgumentNullException(nameof(profesor));

            Curso curso = persistencia.ReadCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            ValidarPermisoSobreCurso(curso, profesor);

            return new List<Alumno>(curso.Alumnos);
        }

        /// <summary>
        /// Verifica que el profesor imparta el curso sobre el que intenta operar.
        /// </summary>
        /// <param name="curso">Curso sobre el que se realiza la operación.</param>
        /// <param name="empleado">Empleado que solicita la operación.</param>
        /// <pre>curso y empleado no deben ser null.</pre>
        /// <pos>Finaliza normalmente si imparte el curso; lanza InvalidOperationException en caso contrario.</pos>
        protected override void ValidarPermisoSobreCurso(Curso curso, Empleado empleado)
        {
            if (!curso.ImparteProfesor(empleado.Login))
                throw new InvalidOperationException("Solo los profesores asignados al curso pueden matricular o consultar alumnos en él.");
        }
    }
}