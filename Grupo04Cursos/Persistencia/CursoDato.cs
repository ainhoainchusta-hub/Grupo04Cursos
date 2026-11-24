using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class CursoDato : Entity<String>
    {
        internal string Titulo { get; set; }
        internal int Horas { get; set; }
        internal decimal Precio { get; set; }
        internal bool Habilitado { get; set; }
        internal string DniGestor { get; set; }

        internal CursoDato(string codigo, string titulo, int horas, decimal precio, bool habilitado, string dniGestor)
        : base(codigo)
        {
            Titulo = titulo;
            Horas = horas;
            Precio = precio;
            Habilitado = habilitado;
            DniGestor = dniGestor;
        }
    }
}