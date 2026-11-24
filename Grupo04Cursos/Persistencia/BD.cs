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
        private static Tabla<string, CursoDato> tabla curso;
            // por cada tabla

            internal static ConditionalWeakTable<String, CursoDato> tablaCurso
        {
            get
            {
                if (tablaCurso == null)
                {
                    tablaCurso =
                }
            }
        }
    }

}