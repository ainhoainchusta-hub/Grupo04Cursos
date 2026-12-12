using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad de persistencia de un Alumno, indexada por su CodigoAlumno.
    /// </summary>
    internal class AlumnoDato : Entity<string>
    {
        private string nombre;
        private readonly string dni;

        /// <summary>
        /// Inicializa una nueva instancia de AlumnoDato.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único del alumno (clave primaria).</param>
        /// <param name="nombre">Nombre completo del alumno.</param>
        /// <param name="dni">Documento Nacional de Identidad del alumno.</param>
        /// <pre>codigoAlumno, nombre y dni deben estar inicializados.</pre>
        /// <pos>La instancia de AlumnoDato queda creada con su clave primaria establecida en codigoAlumno.</pos>
        internal AlumnoDato(string codigoAlumno, string nombre, string dni) : base(codigoAlumno)
        {
            this.nombre = nombre;
            this.dni = dni;
        }

        /// <summary>
        /// Obtiene o establece el nombre completo del alumno.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado.</pre>
        /// <pos>Devuelve o actualiza el nombre almacenado del alumno.</pos>
        internal string Nombre
        {
            get { return this.nombre; }
            set { this.nombre = value; }
        }

        /// <summary>
        /// Obtiene el Documento Nacional de Identidad del alumno.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el DNI del alumno.</pos>
        internal string Dni
        {
            get { return this.dni; }
        }
    }
}