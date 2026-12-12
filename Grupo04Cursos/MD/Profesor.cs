using System;

namespace MD
{
    /// <summary>
    /// Representa a un empleado con rol de Profesor, encargado de impartir y configurar el contenido de los cursos asignados.
    /// </summary>
    public class Profesor : Empleado
    {
        private readonly string nss;
        private string especialidad;

        /// <summary>
        /// Inicializa una nueva instancia de la clase Profesor.
        /// </summary>
        /// <param name="login">Identificador único de acceso del profesor.</param>
        /// <param name="contrasena">Contraseña de acceso del profesor.</param>
        /// <param name="nombre">Nombre completo del profesor.</param>
        /// <param name="nss">Número de la Seguridad Social del profesor.</param>
        /// <param name="especialidad">Cadena de texto que describe la especialidad del profesor.</param>
        /// <pre>Ninguno de los parámetros (login, contrasena, nombre, nss, especialidad) debe ser nulo ni vacío.</pre>
        /// <pos>El profesor queda inicializado con sus datos de Empleado, su NSS inmutable y su especialidad.</pos>
        public Profesor(string login, string contrasena, string nombre, string nss, string especialidad)
            : base(login, contrasena, nombre)
        {
            if (string.IsNullOrWhiteSpace(nss))
                throw new ArgumentException("El NSS no puede estar vacío.", nameof(nss));
            if (string.IsNullOrWhiteSpace(especialidad))
                throw new ArgumentException("La especialidad no puede estar vacía.", nameof(especialidad));

            this.nss = nss;
            this.especialidad = especialidad;
        }

        /// <summary>
        /// Obtiene el Número de la Seguridad Social del profesor.
        /// </summary>
        /// <pre>La instancia de Profesor debe estar inicializada.</pre>
        /// <pos>Devuelve el NSS del profesor.</pos>
        public string Nss { get { return this.nss; } }

        /// <summary>
        /// Obtiene o establece la especialidad del profesor.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza la especialidad del profesor; si es nula o vacía lanza ArgumentException.</pos>
        public string Especialidad
        {
            get { return this.especialidad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La especialidad no puede estar vacía.", nameof(value));
                this.especialidad = value;
            }
        }

        /// <summary>
        /// Devuelve una representación en cadena de texto del profesor con su rol, datos básicos y especialidad.
        /// </summary>
        /// <pre>La instancia de Profesor debe estar inicializada.</pre>
        /// <pos>Devuelve una cadena con el formato "[Profesor] Nombre (Login) - Especialidad".</pos>
        public override string ToString()
        {
            return string.Format("[Profesor] {0} - {1}", base.ToString(), this.especialidad);
        }
    }
}