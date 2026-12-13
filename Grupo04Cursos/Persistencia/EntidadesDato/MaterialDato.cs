using System;
using MD;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad de persistencia de un Material didáctico, indexada por clave compuesta (codigoCurso#numeroCapitulo#nombreArchivo).
    /// </summary>
    internal class MaterialDato : Entity<string>
    {
        private readonly string codigoCurso;
        private readonly int numeroCapitulo;
        private readonly string nombreArchivo;
        private string descripcion;
        private bool disponible;
        private readonly FormatoArchivo formato;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="MaterialDato"/> vinculada a un curso y capítulo concretos.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo al que pertenece el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material.</param>
        /// <param name="descripcion">Descripción textual del contenido del material.</param>
        /// <param name="disponible">Indica si el material es visible para los alumnos.</param>
        /// <param name="formato">Formato multimedia o documental del archivo.</param>
        /// <pre>codigoCurso, nombreArchivo y descripcion deben estar inicializados y numeroCapitulo debe ser mayor que 0.</pre>
        /// <pos>La instancia de MaterialDato queda creada con clave primaria compuesta generada a partir de curso, capítulo y archivo.</pos>
        internal MaterialDato(string codigoCurso, int numeroCapitulo, string nombreArchivo, string descripcion, bool disponible, FormatoArchivo formato)
            : base(GenerarClave(codigoCurso, numeroCapitulo, nombreArchivo))
        {
            this.codigoCurso = codigoCurso;
            this.numeroCapitulo = numeroCapitulo;
            this.nombreArchivo = nombreArchivo;
            this.descripcion = descripcion;
            this.disponible = disponible;
            this.formato = formato;
        }

        /// <summary>
        /// Genera la clave primaria compuesta utilizada para indexar un material en BD.TablaMateriales.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <param name="nombreArchivo">Nombre del archivo.</param>
        /// <pre>codigoCurso y nombreArchivo deben estar inicializados.</pre>
        /// <pos>Devuelve la cadena única con el formato "codigoCurso#numeroCapitulo#nombreArchivo".</pos>
        internal static string GenerarClave(string codigoCurso, int numeroCapitulo, string nombreArchivo)
        {
            return codigoCurso + "#" + numeroCapitulo + "#" + nombreArchivo;
        }

        /// <summary>
        /// Obtiene el código del curso al que pertenece el material.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el código del curso propietario.</pos>
        internal string CodigoCurso { get { return this.codigoCurso; } }

        /// <summary>
        /// Obtiene el número del capítulo donde se encuentra el material.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el número entero del capítulo.</pos>
        internal int NumeroCapitulo { get { return this.numeroCapitulo; } }

        /// <summary>
        /// Obtiene el nombre del archivo asociado al material.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el nombre del archivo almacenado.</pos>
        internal string NombreArchivo { get { return this.nombreArchivo; } }

        /// <summary>
        /// Obtiene o establece la descripción del material didáctico.
        /// </summary>
        /// <pre>Al asignar un valor, este debe estar inicializado.</pre>
        /// <pos>Devuelve o actualiza la descripción del material.</pos>
        internal string Descripcion
        {
            get { return this.descripcion; }
            set { this.descripcion = value; }
        }

        /// <summary>
        /// Obtiene o establece si el material está disponible para los alumnos.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve o actualiza el indicador de disponibilidad del material.</pos>
        internal bool Disponible
        {
            get { return this.disponible; }
            set { this.disponible = value; }
        }

        /// <summary>
        /// Obtiene el formato de archivo del material didáctico.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el valor de <see cref="FormatoArchivo"/> del material.</pos>
        internal FormatoArchivo Formato { get { return this.formato; } }
    }
}
