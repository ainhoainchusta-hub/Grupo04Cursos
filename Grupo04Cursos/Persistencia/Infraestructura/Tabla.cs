using System.Collections.ObjectModel;

namespace Persistencia
{
    /// <summary>
    /// Colección genérica indexada por clave primaria que almacena entidades de persistencia derivadas de Entity&lt;T&gt;.
    /// </summary>
    /// <typeparam name="T">Tipo de dato de la clave primaria utilizada para indexar los elementos.</typeparam>
    /// <typeparam name="U">Tipo de entidad de persistencia almacenada en la tabla, que debe heredar de Entity&lt;T&gt;.</typeparam>
    internal class Tabla<T, U> : KeyedCollection<T, U> where U : Entity<T>
    {
        /// <summary>
        /// Extrae la clave primaria (Id) de una entidad para su indexación interna en la tabla.
        /// </summary>
        /// <param name="item">Instancia de la entidad de persistencia de la cual obtener la clave.</param>
        /// <pre>El parámetro item no debe ser null.</pre>
        /// <pos>Devuelve el valor de item.Id como clave única de la colección.</pos>
        protected override T GetKeyForItem(U item)
        {
            return item.Id;
        }
    }
}