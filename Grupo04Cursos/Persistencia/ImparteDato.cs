using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class ImparteDato : Entity<String>
    {
        private string loginProfesor;
        private string codigoCurso;

        internal ImparteDato(string loginProfesor, string codigoCurso)
            : base(GenerarClave(loginProfesor, codigoCurso))
        {
            this.loginProfesor = loginProfesor;
            this.codigoCurso = codigoCurso;
        }

        internal static string GenerarClave(string loginProfesor, string codigoCurso)
        {
            return loginProfesor + "#" + codigoCurso;
        }

        internal string LoginProfesor { get { return this.loginProfesor; } }
        internal string CodigoCurso { get { return this.codigoCurso; } }
    }
}