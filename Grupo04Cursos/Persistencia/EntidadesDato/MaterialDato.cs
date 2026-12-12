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

        internal static string GenerarClave(string codigoCurso, int numeroCapitulo, string nombreArchivo)
        {
            return codigoCurso + "#" + numeroCapitulo + "#" + nombreArchivo;
        }

        internal string CodigoCurso { get { return this.codigoCurso; } }
        internal int NumeroCapitulo { get { return this.numeroCapitulo; } }
        internal string NombreArchivo { get { return this.nombreArchivo; } }

        internal string Descripcion
        {
            get { return this.descripcion; }
            set { this.descripcion = value; }
        }

        internal bool Disponible
        {
            get { return this.disponible; }
            set { this.disponible = value; }
        }

        internal FormatoArchivo Formato { get { return this.formato; } }
    }
}