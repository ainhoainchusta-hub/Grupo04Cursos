using System;
using MD;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad de persistencia de un Material didáctico, indexada por clave compuesta (codigoCurso#numeroCapitulo#nombreArchivo).
    /// </summary>
    internal class MaterialDato : Entity<string>
    {
        private string codigoCurso;
        private int numeroCapitulo;
        private string nombreArchivo;
        private string descripcion;
        private bool disponible;
        private FormatoArchivo formato;

        /// <summary>
        /// Inicializa una nueva instancia de MaterialDato vinculada a un capítulo concreto de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso al que pertenece el material.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material (único dentro del capítulo).</param>
        /// <param name="descripcion">Descripción del contenido del material.</param>
        /// <param name="disponible">Indica si el material está disponible para los alumnos del curso.</param>
        /// <param name="formato">Formato permitido del archivo (Pdf, Mp4, Mp3 o Jpg).</param>
        /// <pre>codigoCurso, nombreArchivo y descripcion deben estar inicializados y numeroCapitulo debe ser mayor que 0.</pre>
        /// <pos>La instancia de MaterialDato queda creada con clave primaria compuesta y todos sus atributos inicializados.</pos>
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
        /// <param name="nombreArchivo">Nombre del archivo del material.</param>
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
        /// <pos>Devuelve el código del curso asociado.</pos>
        internal string CodigoCurso
        {
            get { return this.codigoCurso; }
        }

        /// <summary>
        /// Obtiene el número del capítulo al que pertenece el material.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el número entero del capítulo asociado.</pos>
        internal int NumeroCapitulo
        {
            get { return this.numeroCapitulo; }
        }

        /// <summary>
        /// Obtiene el nombre del archivo del material.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el nombre de archivo almacenado.</pos>
        internal string NombreArchivo
        {
            get { return this.nombreArchivo; }
        }

        /// <summary>
        /// Obtiene o establece la descripción del material.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado.</pre>
        /// <pos>Devuelve o actualiza la descripción del material.</pos>
        internal string Descripcion
        {
            get { return this.descripcion; }
            set { this.descripcion = value; }
        }

        /// <summary>
        /// Obtiene o establece si el material está disponible para los alumnos del curso.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve o actualiza el estado booleano de disponibilidad del material.</pos>
        internal bool Disponible
        {
            get { return this.disponible; }
            set { this.disponible = value; }
        }

        /// <summary>
        /// Obtiene o establece el formato de archivo del material.
        /// </summary>
        /// <pre>El valor asignado debe pertenecer a la enumeración FormatoArchivo.</pre>
        /// <pos>Devuelve o actualiza el formato del material.</pos>
        internal FormatoArchivo Formato
        {
            get { return this.formato; }
            set { this.formato = value; }
        }
    }
}