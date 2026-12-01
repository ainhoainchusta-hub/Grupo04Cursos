using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class AlumnoDato
    {
        private string codigoAlumno;
        private string nombre;
        private string dni;
        
        public AlumnoDato()
        {

        }
        public AlumnoDato(string codigoAlumno, string nombre, string dni)
        {
            this.codigoAlumno = codigoAlumno;
            this.nombre = nombre;
            this.dni = dni;
        }

        public string CodigoAlumno
        {
            get
            {
                return this.codigoAlumno;
            }
            set
            {
                this.codigoAlumno = value;
            }

        }
        public string Nombre
        {
            get
            {
                return this.nombre;
            }
            set
            {
                this.nombre = value;
            }
        }
        public string Dni
        {
            get
            {
                return this.dni;
            }
            set
            {
                this.dni = value;
            }
        }
    }
}