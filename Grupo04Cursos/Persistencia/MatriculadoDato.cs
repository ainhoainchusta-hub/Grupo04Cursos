using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la relación N:N Matriculado entre un Alumno y un Curso en la capa de persistencia.
    /// </summary>
    internal class MatriculadoDato : Entity<string>
    {
        private string codigoAlumno;
        private string codigoCurso;

        /// <summary>
        /// Inicializa una nueva instancia de MatriculadoDato vinculando un alumno con un curso.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único obligatorio del alumno matriculado.</param>
        /// <param name="codigoCurso">Código identificador del curso en el que se matricula.</param>
        /// <pre>codigoAlumno y codigoCurso deben estar inicializados y no ser vacíos.</pre>
        /// <pos>La instancia queda creada con la clave primaria compuesta "codigoAlumno#codigoCurso".</pos>
        internal MatriculadoDato(string codigoAlumno, string codigoCurso)
            : base(GenerarClave(codigoAlumno, codigoCurso))
        {
            this.codigoAlumno = codigoAlumno;
            this.codigoCurso = codigoCurso;
        }

        /// <summary>
        /// Genera la clave primaria compuesta para indexar la matrícula en BD.TablaMatriculado.
        /// </summary>
        /// <param name="codigoAlumno">Código del alumno.</param>
        /// <param name="codigoCurso">Código del curso.</param>
        /// <pre>codigoAlumno y codigoCurso deben estar inicializados.</pre>
        /// <pos>Devuelve la cadena única con el formato "codigoAlumno#codigoCurso".</pos>
        internal static string GenerarClave(string codigoAlumno, string codigoCurso)
        {
            return codigoAlumno + "#" + codigoCurso;
        }

        /// <summary>
        /// Obtiene el código del alumno matriculado.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el código único del alumno.</pos>
        internal string CodigoAlumno
        {
            get { return this.codigoAlumno; }
        }

        /// <summary>
        /// Obtiene el código del curso en el que está matriculado el alumno.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el código del curso.</pos>
        internal string CodigoCurso
        {
            get { return this.codigoCurso; }
        }
    }
}