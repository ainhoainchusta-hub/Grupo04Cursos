using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD
{
    public class Capitulo
    {
        private String numero;
        private String titulo;

        public Capitulo()
        {
            this.numero = "";
            this.titulo = "";
        }

        public Capitulo(String numero, String titulo)
        {
            this.numero = numero;
            this.titulo = titulo;
        }

        public string Numero
        {
            get
            {
                return (this.numero);
            }
            set
            {
                this.numero = value;
            }
        }

        public string Titulo
        {
            get
            {
                return (this.titulo);
            }
            set
            {
                this.titulo = value;
            }
        }
    }
}