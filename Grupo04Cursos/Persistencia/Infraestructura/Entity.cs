using System;

namespace Persistencia
{
    /// <summary>
    /// Clase base genérica para todas las entidades de la capa de persistencia, encapsulando su clave primaria.
    /// </summary>
    /// <typeparam name="T">Tipo de dato de la clave primaria que identifica de forma única a la entidad.</typeparam>
    internal class Entity<T>
    {
        private readonly T id;

        /// <summary>
        /// Inicializa una nueva instancia de la clase Entity con su identificador único.
        /// </summary>
        /// <param name="id">Valor de la clave primaria de la entidad.</param>
        /// <pre>El parámetro id debe estar inicializado y no ser nulo.</pre>
        /// <pos>La instancia queda creada con su clave primaria establecida en id de forma inmutable.</pos>
        internal Entity(T id)
        {
            this.id = id;
        }

        /// <summary>
        /// Obtiene el identificador único (clave primaria) de la entidad.
        /// </summary>
        /// <pre>La instancia debe estar inicializada.</pre>
        /// <pos>Devuelve el valor de la clave primaria almacenada.</pos>
        internal T Id
        {
            get
            {
                return this.id;
            }
        }
    }
}