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
                AlumnoDato alumno= new AlumnoDato(a.CodigoAlumno, a.Nombre, a.Dni);
                return (alumno);
            }
        }

        internal CursoDato CursoDatoCurso(Curso c)
        {
            if (c == null)
            {
                return (null);
            }
            else
            {
                CursoDato curso = new CursoDato(c.Codigo, c.Titulo, c.NumeroHoras, c.Precio, c.Habilitado, c.IdGestor);
                return (curso);
            }
        }
    }
}