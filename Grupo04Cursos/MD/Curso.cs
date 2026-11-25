using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD
{
    public class Curso : IEquatable<Curso>
    {
        private string codigo;
        private string titulo;
        private int numeroHoras;
        private decimal precio;
        private bool habilitado;

        public Curso()
        {

        }

        public Curso(string codigo, string titulo, int numeroHoras, decimal precio, bool habilitado)
        {
            this.codigo = codigo;
            this.titulo = titulo;
            this.numeroHoras = numeroHoras;
            this.precio = precio;
            this.habilitado = habilitado;
        }

        public string Codigo
        {
            get
            {
                return this.codigo;
            }
        }

        public string Titulo
        {
            get
            {
                return this.titulo;
            }
            set
            {
                this.titulo = value;
            }
        }

        public int NumeroHoras
        {
            get
            {
                return this.numeroHoras;
            }
            set
            {
                this.numeroHoras = value;
            }
        }

        public decimal Precio
        {
            get
            {
                return this.precio;
            }
            set
            {
                this.precio = value;
            }
        }
        public bool Habilitado
        {
            get
            {
                return this.habilitado;
            }
            set
            {
                this.habilitado = value;
            }
        }

        public bool Equals(Curso other)
        {
            
        }
    }
}