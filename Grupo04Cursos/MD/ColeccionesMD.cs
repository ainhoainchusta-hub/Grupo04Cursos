using System.Collections.ObjectModel;

namespace MD
{
    /// <summary>
    /// Colección indexada de objetos Profesor utilizando su Login como clave única.
    /// </summary>
    public class ColeccionProfesores : KeyedCollection<string, Profesor>
    {
        /// <summary>
        /// Extrae la clave única de indexación de un profesor.
        /// </summary>
        /// <param name="item">Instancia de Profesor de la cual obtener la clave.</param>
        /// <pre>El parámetro item no debe ser null.</pre>
        /// <pos>Devuelve el Login del profesor como clave de la colección.</pos>
        protected override string GetKeyForItem(Profesor item)
        {
            return item.Login;
        }
    }

    /// <summary>
    /// Colección indexada de objetos Alumno utilizando su CodigoAlumno como clave única.
    /// </summary>
    public class ColeccionAlumnos : KeyedCollection<string, Alumno>
    {
        /// <summary>
        /// Extrae la clave única de indexación de un alumno.
        /// </summary>
        /// <param name="item">Instancia de Alumno de la cual obtener la clave.</param>
        /// <pre>El parámetro item no debe ser null.</pre>
        /// <pos>Devuelve el CodigoAlumno del alumno como clave de la colección.</pos>
        protected override string GetKeyForItem(Alumno item)
        {
            return item.CodigoAlumno;
        }
    }

    /// <summary>
    /// Colección indexada de objetos Capitulo utilizando su Numero como clave única dentro de un curso.
    /// </summary>
    public class ColeccionCapitulos : KeyedCollection<int, Capitulo>
    {
        /// <summary>
        /// Extrae la clave única de indexación de un capítulo.
        /// </summary>
        /// <param name="item">Instancia de Capitulo de la cual obtener la clave.</param>
        /// <pre>El parámetro item no debe ser null.</pre>
        /// <pos>Devuelve el número entero del capítulo como clave de la colección.</pos>
        protected override int GetKeyForItem(Capitulo item)
        {
            return item.Numero;
        }
    }

    /// <summary>
    /// Colección indexada de objetos Material utilizando su NombreArchivo como clave única dentro de un capítulo.
    /// </summary>
    public class ColeccionMateriales : KeyedCollection<string, Material>
    {
        /// <summary>
        /// Extrae la clave única de indexación de un material didáctico.
        /// </summary>
        /// <param name="item">Instancia de Material de la cual obtener la clave.</param>
        /// <pre>El parámetro item no debe ser null.</pre>
        /// <pos>Devuelve el NombreArchivo del material como clave de la colección.</pos>
        protected override string GetKeyForItem(Material item)
        {
            return item.NombreArchivo;
        }
    }
}