using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class BD
    {
        private static Tabla<string, CursoDato> tablaCursos;
            // por cada tabla
        internal static Tabla<String, CursoDato> TablaCursos
        {
            get
            {
                if (tablaCursos == null)
                {
                    tablaCursos = new Tabla<String, CursoDato>();
                }
                return (tablaCursos);
            }
        }
    }
}