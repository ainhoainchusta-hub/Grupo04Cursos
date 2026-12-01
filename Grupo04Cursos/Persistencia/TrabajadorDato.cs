using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class TrabajadorDato : Entity<String>
    {
        String psw;
        String nombre;

        public TrabajadorDato(String login, String psw, String nombre) : base(login)
        {
            this.psw = psw;
            this.nombre = nombre;
        }
        public String Psw { get { return psw; } set { psw = value; } }
        public String Nombre { get { return nombre; } set { nombre = value; } }
    }
}