using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class GestorDato : TrabajadorDato
    {
        public GestorDato(string login, string psw, string nombre)
            : base(login, psw, nombre)
        {
        }
    }
}
