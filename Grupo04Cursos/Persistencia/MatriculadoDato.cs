using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class MatriculadoDato : Entity<String>
    {
        private string codigoAlumno;
        private string codigoCurso;

        internal MatriculadoDato(string codigoAlumno, string codigoCurso)
            : base(GenerarClave(codigoAlumno, codigoCurso))
        {
            this.codigoAlumno = codigoAlumno;
            this.codigoCurso = codigoCurso;
        }

        internal static string GenerarClave(string codigoAlumno, string codigoCurso)
        {
            return codigoAlumno + "#" + codigoCurso;
        }

        internal string CodigoAlumno { get { return this.codigoAlumno; } }
        internal string CodigoCurso { get { return this.codigoCurso; } }
    }
}
