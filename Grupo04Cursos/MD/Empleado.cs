using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Persistencia")]

namespace MD
{
    /// <summary>
    /// Representa de forma abstracta a un empleado de la empresa (Gestor o Profesor) con acceso al sistema.
    /// </summary>
    public abstract class Empleado : IEquatable<Empleado>
    {
        private readonly string login;
        private string contrasena;
        private string nombre;

        /// <summary>
        /// Inicializa los datos comunes de un empleado.
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado.</param>
        /// <param name="contrasena">Contraseña de acceso asociada al empleado.</param>
        /// <param name="nombre">Nombre completo del empleado.</param>
        /// <pre>Los parámetros login, contrasena y nombre no deben ser nulos, vacíos ni contener solo espacios.</pre>
        /// <pos>El empleado queda inicializado con su login inmutable, contraseña y nombre.</pos>
        protected Empleado(string login, string contrasena, string nombre)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("El login no puede estar vacío.", nameof(login));
            if (string.IsNullOrWhiteSpace(contrasena))
                throw new ArgumentException("La contraseña no puede estar vacía.", nameof(contrasena));
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));

            this.login = login;
            this.contrasena = contrasena;
            this.nombre = nombre;
        }

        /// <summary>
        /// Obtiene el identificador único de acceso del empleado.
        /// </summary>
        /// <pre>La instancia de Empleado debe estar inicializada.</pre>
        /// <pos>Devuelve el login del empleado.</pos>
        public string Login { get { return this.login; } }

        /// <summary>
        /// Obtiene de forma interna la contraseña del empleado exclusivamente para la capa de Persistencia.
        /// </summary>
        /// <pre>La instancia de Empleado debe estar inicializada.</pre>
        /// <pos>Devuelve la contraseña almacenada del empleado.</pos>
        internal string Contrasena { get { return this.contrasena; } }

        /// <summary>
        /// Obtiene o establece el nombre completo del empleado.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza el nombre del empleado; si es nulo o vacío lanza ArgumentException.</pos>
        public string Nombre
        {
            get { return this.nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.", nameof(value));
                this.nombre = value;
            }
        }

        /// <summary>
        /// Comprueba si la contraseña proporcionada coincide con la contraseña del empleado.
        /// </summary>
        /// <param name="password">Contraseña a verificar.</param>
        /// <pre>La instancia de Empleado debe estar inicializada.</pre>
        /// <pos>Devuelve true si password coincide exactamente con la contraseña del empleado; false en caso contrario.</pos>
        public bool ComprobarContrasena(string password)
        {
            return this.contrasena == password;
        }

        /// <summary>
        /// Modifica la contraseña del empleado previa comprobación de la contraseña actual.
        /// </summary>
        /// <param name="actual">Contraseña actual del empleado.</param>
        /// <param name="nueva">Nueva contraseña que se desea establecer.</param>
        /// <pre>actual debe coincidir con la contraseña vigente y nueva no debe ser nula ni vacía.</pre>
        /// <pos>La contraseña del empleado pasa a ser nueva; si actual no coincide lanza InvalidOperationException y si nueva es inválida lanza ArgumentException.</pos>
        public void CambiarContrasena(string actual, string nueva)
        {
            if (!ComprobarContrasena(actual))
                throw new InvalidOperationException("La contraseña actual no es correcta.");
            if (string.IsNullOrWhiteSpace(nueva))
                throw new ArgumentException("La nueva contraseña no puede estar vacía.", nameof(nueva));

            this.contrasena = nueva;
        }

        /// <summary>
        /// Determina si otro empleado es igual al actual comparando su clave natural (Login).
        /// </summary>
        /// <param name="other">Otro objeto Empleado con el que comparar.</param>
        /// <pre>Ninguna; other puede ser null.</pre>
        /// <pos>Devuelve true si other no es null y ambos empleados tienen el mismo Login; false en caso contrario.</pos>
        public bool Equals(Empleado other)
        {
            if (other == null) return false;
            return this.login == other.login;
        }

        /// <summary>
        /// Determina si el objeto especificado es un Empleado igual al actual.
        /// </summary>
        /// <param name="obj">Objeto a comparar con la instancia actual.</param>
        /// <pre>Ninguna; obj puede ser null.</pre>
        /// <pos>Devuelve true si obj es una instancia de Empleado con el mismo Login; false en caso contrario.</pos>
        public override bool Equals(object obj)
        {
            return Equals(obj as Empleado);
        }

        /// <summary>
        /// Devuelve el código hash del empleado basado en su Login.
        /// </summary>
        /// <pre>La instancia de Empleado debe estar inicializada.</pre>
        /// <pos>Devuelve el valor entero hash correspondiente al Login del empleado.</pos>
        public override int GetHashCode()
        {
            return this.login.GetHashCode();
        }

        /// <summary>
        /// Devuelve una representación en cadena de texto del empleado con su nombre y login.
        /// </summary>
        /// <pre>La instancia de Empleado debe estar inicializada.</pre>
        /// <pos>Devuelve una cadena con el formato "Nombre (Login)".</pos>
        public override string ToString()
        {
            return string.Format("{0} ({1})", this.nombre, this.login);
        }
    }
}