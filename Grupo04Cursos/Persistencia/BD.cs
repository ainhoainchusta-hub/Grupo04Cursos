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
        private static Tabla<string, AlumnoDato> tablaAlumno;
        internal static Tabla<string, CursoDato> TablaCursos
        {
            get
            {
                if (tablaCursos == null)
                {
                    tablaCursos = new Tabla<string, CursoDato>();
                }
                return (tablaCursos);
            }
        }

        internal static Tabla<string, AlumnoDato> TablaAlumno
        {
            get
            {
                if(tablaAlumno == null)
                {
                    tablaAlumno = new Tabla<string, AlumnoDato>();
                }

                return (tablaAlumno);
            }
        }
    }
}