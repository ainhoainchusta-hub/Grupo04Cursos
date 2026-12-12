using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la relación N:N Imparte entre un Profesor y un Curso en la capa de persistencia.
    /// </summary>
    internal class ImparteDato : Entity<string>
    {
        private string loginProfesor;
        private string codigoCurso;

        /// <summary>
        /// Inicializa una nueva instancia de ImparteDato vinculando un profesor con un curso.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor que imparte el curso.</param>
        /// <param name="codigoCurso">Código identificador del curso impartido.</param>
        /// <pre>loginProfesor y codigoCurso deben estar inicializados y no ser vacíos.</pre>
        /// <pos>La instancia queda creada con la clave primaria compuesta "loginProfesor#codigoCurso".</pos>
        internal ImparteDato(string loginProfesor, string codigoCurso)
            : base(GenerarClave(loginProfesor, codigoCurso))
        {
            this.loginProfesor = loginProfesor;
            this.codigoCurso = codigoCurso;
        }

        /// <summary>
        /// Genera la clave primaria compuesta para indexar la asignación en BD.TablaImparte.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor.</param>
        /// <param name="codigoCurso">Código del curso.</param>
        /// <pre>loginProfesor y codigoCurso deben estar inicializados.</pre>
        /// <pos>Devuelve la cadena única con el formato "loginProfesor#codigoCurso".</pos>
        internal static string GenerarClave(string loginProfesor, string codigoCurso)
        {
            return loginProfesor + "#" + codigoCurso;
        }

        /// <summary>
        /// Obtiene el login del profesor asignado al curso.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el login del profesor.</pos>
        internal string LoginProfesor
        {
            get { return this.loginProfesor; }
        }

        /// <summary>
        /// Obtiene el código del curso impartido por el profesor.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el código del curso.</pos>
        internal string CodigoCurso
        {
            get { return this.codigoCurso; }
        }
    }
}