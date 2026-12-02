using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class MaterialDato : Entity<String>
    {
        private string codigoCurso;
        private int numeroCapitulo;
        private string nombreArchivo;
        private string descripcion;
        private bool disponible;
        private FormatoArchivo formato;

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
        internal FormatoArchivo Formato
        {
            get { return this.formato; }
            set { this.formato = value; }
        }
    }
}