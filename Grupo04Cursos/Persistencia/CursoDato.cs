using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad de persistencia de un Curso, indexada por su código identificador.
    /// </summary>
    internal class CursoDato : Entity<string>
    {
        private string titulo;
        private int numeroHoras;
        private double precio;
        private bool habilitado;
        private readonly string idGestor;

        /// <summary>
        /// Inicializa una nueva instancia de CursoDato.
        /// </summary>
        /// <param name="codigo">Código identificador único del curso (clave primaria).</param>
        /// <param name="titulo">Título descriptivo del curso.</param>
        /// <param name="horas">Número total de horas lectivas del curso.</param>
        /// <param name="precio">Precio económico del curso.</param>
        /// <param name="habilitado">Estado de habilitación del curso.</param>
        /// <param name="idGestor">Login del gestor responsable del curso.</param>
        /// <pre>codigo, titulo e idGestor deben estar inicializados, horas > 0 y precio >= 0.</pre>
        /// <pos>La instancia de CursoDato queda creada con su clave primaria establecida en codigo.</pos>
        internal CursoDato(string codigo, string titulo, int horas, double precio, bool habilitado, string idGestor)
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
            get { return this.titulo; }
            set { this.titulo = value; }
        }

        internal int NumeroHoras
        {
            get { return this.numeroHoras; }
            set { this.numeroHoras = value; }
        }

        internal double Precio
        {
            get { return this.precio; }
            set { this.precio = value; }
        }

        internal bool Habilitado
        {
            get { return this.habilitado; }
            set { this.habilitado = value; }
        }

        internal string IdGestor
        {
            get { return this.idGestor; }
        }
    }
}