using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class AlumnoDato : Entity<String>
    {
        private string nombre;
        private string dni;

        public AlumnoDato(string codigoAlumno, string nombre, string dni) : base(codigoAlumno)
        {
            this.nombre = nombre;
            this.dni = dni;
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