using System;

namespace Persistencia
{
    /// <summary>
    /// Representa la entidad de persistencia correspondiente a un Gestor, derivada de TrabajadorDato.
    /// </summary>
    internal class GestorDato : TrabajadorDato
    {
        /// <summary>
        /// Inicializa una nueva instancia de GestorDato con sus datos básicos de acceso e identificación.
        /// </summary>
        /// <param name="login">Identificador único de acceso del gestor (clave primaria).</param>
        /// <param name="psw">Contraseña asociada al gestor.</param>
        /// <param name="nombre">Nombre completo del gestor.</param>
        /// <pre>Los parámetros login, psw y nombre deben estar inicializados y no ser vacíos.</pre>
        /// <pos>La instancia de GestorDato queda inicializada con su clave primaria establecida en login.</pos>
        public GestorDato(string login, string psw, string nombre)
            : base(login, psw, nombre)
        {
        }
    }
}