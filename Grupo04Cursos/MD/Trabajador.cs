using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD
{
    public class Trabajador
    {
        String login;
        String psw;
        String nombre;

        public Trabajador(String login, String psw, String nombre)
        {
            this.login = login;
            this.psw = psw;
            this.nombre = nombre;
        }
        public String Login { get { return login; } }
        public String Psw { get { return psw; } set { psw = value; } }
        public String Nombre { get { return nombre; } set { nombre = value; } }
    }
}