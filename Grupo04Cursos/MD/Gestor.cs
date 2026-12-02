namespace MD
{
    /// <summary>
    /// Representa a un empleado con rol de Gestor, responsable de altas, bajas y administración de cursos, profesores y alumnos.
    /// </summary>
    public class Gestor : Empleado
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase Gestor.
        /// </summary>
        /// <param name="login">Identificador único de acceso del gestor.</param>
        /// <param name="contrasena">Contraseña de acceso del gestor.</param>
        /// <param name="nombre">Nombre completo del gestor.</param>
        /// <pre>Los parámetros login, contrasena y nombre no deben ser nulos ni vacíos.</pre>
        /// <pos>El gestor queda inicializado con los datos heredados de Empleado.</pos>
        public Gestor(string login, string contrasena, string nombre)
            : base(login, contrasena, nombre)
        {
        }

        /// <summary>
        /// Devuelve una representación en cadena de texto del gestor identificando su rol.
        /// </summary>
        /// <pre>La instancia de Gestor debe estar inicializada.</pre>
        /// <pos>Devuelve una cadena con el formato "[Gestor] Nombre (Login)".</pos>
        public override string ToString()
        {
            return "[Gestor] " + base.ToString();
        }
    }
}