using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD
{
    public class Material
    {
        private String descripcion;
        private bool disponible;
        private String nombreArchivo;
        private FormatoArchivo formato;

        public Material()
        {
            this.descripcion = "";
            this.disponible = false;
            this.nombreArchivo = "";
        }

        public Material(String descripcion, bool disponible, String nombreArchivo, FormatoArchivo formato)
        {
            this.descripcion = descripcion;
            this.disponible = disponible;
            this.nombreArchivo = nombreArchivo;
            this.formato = formato;
        }

        public String Descripcion
        {
            get
            {
                return (this.descripcion);
            }
            set
            {
                this.descripcion = value;
            }
        }

        public bool Disponible
        {
            get
            {
                return (this.disponible);
            }
            set
            {
                this.disponible = value;
            }
        }

        public String NombreArchivo
        {
            get
            {
                return (this.nombreArchivo);
            }
            set
            {
                this.nombreArchivo = value;
            }
        }

        public FormatoArchivo Formato
        {
            get
            {
                return (this.formato);
            }
            set
            {
                this.formato = formato;
            }
        }
    }
}