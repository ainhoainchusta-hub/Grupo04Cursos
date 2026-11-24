using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace MD
{
    public class Profesor : Trabajador
    {
        String nss; //es numerico pero asi no se omite los ceros del principio
        String especialidad;

        public Profesor(String login, String psw, String nombre, String nss, String especialidad) : base(login, psw, nombre)
        {
            this.nss = nss;
            this.especialidad = especialidad;
        }
        public String Nss { get { return nss; } }
        public String Especialidad { get { return especialidad; } set { this.especialidad = value; } }

    }
}