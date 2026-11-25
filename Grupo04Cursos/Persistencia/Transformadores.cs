using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class Transformadores
    {
        internal Transformadores()
        {

        }

        internal AlumnoDato AAlumnoDato(Alumno a)
        {
            if(a == null)
            {
                return (null);
            }
            else
            {
                AlumnoDato alumno= new AlumnoDato();
                alumno.CodigoAlumno = a.CodigoAlumno;
                alumno.Nombre = a.Nombre;
                alumno.Dni = a.Dni;
                return (alumno);
            }
        }
    }
}