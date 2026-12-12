using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad de persistencia correspondiente a un Profesor, derivada de EmpleadoDato.
    /// </summary>
    internal class ProfesorDato : EmpleadoDato
    {
        private readonly string nss; // Se almacena como string para conservar posibles ceros iniciales
        private string especialidad;

        /// <summary>
        /// Inicializa una nueva instancia de ProfesorDato con sus datos de acceso, identificación y especialidad.
        /// </summary>
        /// <param name="login">Identificador único de acceso del profesor (clave primaria).</param>
        /// <param name="psw">Contraseña asociada al profesor.</param>
        /// <param name="nombre">Nombre completo del profesor.</param>
        /// <param name="nss">Número de la Seguridad Social único del profesor.</param>
        /// <param name="especialidad">Cadena de texto que describe la especialidad docente del profesor.</param>
        /// <pre>Los parámetros login, psw, nombre, nss y especialidad deben estar inicializados y no ser vacíos.</pre>
        /// <pos>La instancia de ProfesorDato queda creada con su clave primaria en login, su NSS inmutable y su especialidad inicializada.</pos>
        internal ProfesorDato(string login, string psw, string nombre, string nss, string especialidad)
            : base(login, psw, nombre)
        {
            this.nss = nss;
            this.especialidad = especialidad;
        }

        /// <summary>
        /// Obtiene el Número de la Seguridad Social del profesor.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el NSS almacenado del profesor.</pos>
        internal string Nss
        {
            get { return this.nss; }
        }

        /// <summary>
        /// Obtiene o establece la especialidad docente del profesor.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza la especialidad almacenada del profesor.</pos>
        internal string Especialidad
        {
            get { return this.especialidad; }
            set { this.especialidad = value; }
        }
    }
}