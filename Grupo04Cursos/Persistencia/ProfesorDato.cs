using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class ProfesorDato : TrabajadorDato
    {
        String nss; //es numerico pero asi no se omite los ceros del principio
        String especialidad;

        public ProfesorDato(String login, String psw, String nombre, String nss, String especialidad) : base(login, psw, nombre)
        {
            this.nss = nss;
            this.especialidad = especialidad;
        }
        public String Nss { get { return nss; } }
        public String Especialidad
        {
            get { return especialidad; }
            set
            {
                this.especialidad = value;
            }
        }
    }
}