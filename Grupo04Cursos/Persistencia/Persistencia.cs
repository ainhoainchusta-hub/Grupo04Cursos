using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    public class Persistencia
    {
        private static Transformadores transformadores;
        
        public static void Create(Alumno a)
        {
            BD.TablaAlumnos.Add(transformadores.AAlumnoDato(a));
        }

    }
}