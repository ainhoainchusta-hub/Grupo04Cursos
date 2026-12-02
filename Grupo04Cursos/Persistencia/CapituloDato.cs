using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class CapituloDato : Entity<String>
    {
        private string codigoCurso;
        private int numero;
        private string titulo;

        internal CapituloDato(string codigoCurso, int numero, string titulo)
            : base(GenerarClave(codigoCurso, numero))
        {
            this.codigoCurso = codigoCurso;
            this.numero = numero;
            this.titulo = titulo;
        }

        internal static string GenerarClave(string codigoCurso, int numero)
        {
            return codigoCurso + "#" + numero;
        }

        internal string CodigoCurso { get { return this.codigoCurso; } }
        internal int Numero { get { return this.numero; } }
        internal string Titulo
        {
            get { return this.titulo; }
            set { this.titulo = value; }
        }
    }
}