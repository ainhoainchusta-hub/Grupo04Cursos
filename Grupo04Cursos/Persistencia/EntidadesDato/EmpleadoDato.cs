using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad base de persistencia para los empleados del sistema (Gestor y Profesor), indexada por su login.
    /// </summary>
    internal class EmpleadoDato : Entity<string>
    {
        private string psw;
        private string nombre;

        /// <summary>
        /// Inicializa una nueva instancia de la clase EmpleadoDato con sus credenciales y nombre.
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado (clave primaria).</param>
        /// <param name="psw">Contraseña de acceso asociada al empleado.</param>
        /// <param name="nombre">Nombre completo del empleado.</param>
        /// <pre>Los parámetros login, psw y nombre deben estar inicializados y no ser vacíos.</pre>
        /// <pos>La instancia de EmpleadoDato queda creada con su clave primaria establecida en login y sus datos inicializados.</pos>
        internal EmpleadoDato(string login, string psw, string nombre) : base(login)
        {
            this.psw = psw;
            this.nombre = nombre;
        }

        /// <summary>
        /// Obtiene o establece la contraseña almacenada del empleado.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza la contraseña almacenada del empleado.</pos>
        internal string Psw
        {
            get { return this.psw; }
            set { this.psw = value; }
        }

        /// <summary>
        /// Obtiene o establece el nombre completo del empleado.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza el nombre almacenado del empleado.</pos>
        internal string Nombre
        {
            get { return this.nombre; }
            set { this.nombre = value; }
        }
    }
}