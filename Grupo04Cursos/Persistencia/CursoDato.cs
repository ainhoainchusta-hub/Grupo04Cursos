using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistencia
{
    internal class CursoDato : Entity<String>
    {
        private string titulo;
        private int numeroHoras;
        private decimal precio;
        private bool habilitado;
        private string idGestor;
        
        internal CursoDato(string codigo, string titulo, int horas, decimal precio, bool habilitado, string idGestor)
        : base(codigo)
        {
            this.titulo = titulo;
            this.numeroHoras = horas;
            this.precio = precio;
            this.habilitado = habilitado;
            this.idGestor = idGestor;
        }

        internal string Titulo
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

        internal int NumeroHoras
        {
            get
            {
                return (this.numeroHoras);
            }
            set
            {
                this.numeroHoras = value;
            }
        }

        internal decimal Precio
        {
            get
            {
                return (this.precio);
            }
            set
            {
                this.precio = value;
            }
        }

        internal bool Habilitado
        {
            get
            {
                return (this.habilitado);
            }
            set
            {
                this.habilitado = value;
            }
        }

        internal string IdGestor
        {
            get
            {
                return (this.idGestor);
            }
            set
            {
                this.idGestor = value;
            }
        }
    }
}