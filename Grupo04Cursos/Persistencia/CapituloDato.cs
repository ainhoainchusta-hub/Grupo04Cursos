using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad de persistencia de un Capítulo perteneciente a un curso, indexada por clave compuesta (codigoCurso#numero).
    /// </summary>
    internal class CapituloDato : Entity<string>
    {
        private string codigoCurso;
        private int numero;
        private string titulo;

        /// <summary>
        /// Inicializa una nueva instancia de CapituloDato asociada a un curso concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso al que pertenece el capítulo.</param>
        /// <param name="numero">Número secuencial del capítulo dentro del curso.</param>
        /// <param name="titulo">Título descriptivo del capítulo.</param>
        /// <pre>codigoCurso y titulo deben estar inicializados y numero debe ser mayor que 0.</pre>
        /// <pos>La instancia de CapituloDato queda creada con clave primaria compuesta generada a partir de codigoCurso y numero.</pos>
        internal CapituloDato(string codigoCurso, int numero, string titulo)
            : base(GenerarClave(codigoCurso, numero))
        {
            this.codigoCurso = codigoCurso;
            this.numero = numero;
            this.titulo = titulo;
        }

        /// <summary>
        /// Genera la clave primaria compuesta utilizada para indexar un capítulo en BD.TablaCapitulos.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número del capítulo dentro del curso.</param>
        /// <pre>codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve la cadena única con el formato "codigoCurso#numero".</pos>
        internal static string GenerarClave(string codigoCurso, int numero)
        {
            return codigoCurso + "#" + numero;
        }

        /// <summary>
        /// Obtiene el código del curso al que pertenece el capítulo.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el código del curso propietario del capítulo.</pos>
        internal string CodigoCurso
        {
            get { return this.codigoCurso; }
        }

        /// <summary>
        /// Obtiene el número identificador del capítulo dentro del curso.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el número entero del capítulo.</pos>
        internal int Numero
        {
            get { return this.numero; }
        }

        /// <summary>
        /// Obtiene o establece el título descriptivo del capítulo.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado.</pre>
        /// <pos>Devuelve o actualiza el título almacenado del capítulo.</pos>
        internal string Titulo
        {
            get { return this.titulo; }
            set { this.titulo = value; }
        }
    }
}}