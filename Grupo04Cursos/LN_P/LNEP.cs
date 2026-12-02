using System;
using MD;
using Persistencia;

namespace LN_P
{
    /// <summary>
    /// Lógica de negocio base para la autenticación y consulta de rol de los empleados del sistema.
    /// </summary>
    public class LNEP
    {
        protected readonly IPersistencia persistencia;

        /// <summary>
        /// Inicializa el módulo de lógica de negocio de empleados/profesores con la persistencia inyectada.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para operar contra la persistencia.</pos>
        public LNEP(IPersistencia persistencia)
        {
            if (persistencia == null)
                throw new ArgumentNullException(nameof(persistencia));

            this.persistencia = persistencia;
        }

        /// <summary>
        /// Valida las credenciales de un empleado y devuelve la instancia correspondiente (Gestor o Profesor).
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado.</param>
        /// <param name="password">Contraseña introducida por el empleado.</param>
        /// <pre>El login y la contraseña no deben ser nulos ni vacíos.</pre>
        /// <pos>Devuelve el objeto Empleado autenticado si las credenciales son correctas; de lo contrario, lanza InvalidOperationException.</pos>
        public Empleado Autenticar(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("El login no puede estar vacío.", nameof(login));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña no puede estar vacía.", nameof(password));

            Empleado empleado = persistencia.ReadEmpleado(login);
            if (empleado == null || !empleado.ComprobarContrasena(password))
                throw new InvalidOperationException("Credenciales incorrectas.");

            return empleado;
        }

        /// <summary>
        /// Obtiene el rol asociado a un empleado registrado en el sistema.
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado.</param>
        /// <pre>El login no debe ser vacío y el empleado debe existir en el sistema.</pre>
        /// <pos>Retorna "Gestor" si es una instancia de Gestor o "Profesor" si es una instancia de Profesor.</pos>
        public string ObtenerRol(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("El login no puede estar vacío.", nameof(login));

            Empleado empleado = persistencia.ReadEmpleado(login);
            if (empleado == null)
                throw new InvalidOperationException("No existe ningún empleado con el login indicado.");

            if (empleado is Gestor)
                return "Gestor";
            if (empleado is Profesor)
                return "Profesor";

            throw new InvalidOperationException("El empleado no tiene un rol reconocido en el sistema.");
        }
    }
}