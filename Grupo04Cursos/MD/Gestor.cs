using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD
{
    public class Gestor : Trabajador
    {


        public Gestor(String login, String psw, String nombre) : base(login, psw, nombre)
        {
        }
    }
}