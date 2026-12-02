using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ILN
{
    /// <summary>
    /// Interfaz de Lógica de Negocio con las operaciones exclusivas del rol Profesor.
    /// </summary>

    public interface ILNP : ILNE
    {/// <summary>
     /// Obtiene la información detallada del profesor autenticado actualmente.
     /// </summary>
     /// <pre>El profesor debe haber iniciado sesión en el sistema.</pre>
     /// <pos>Retorna el objeto Profesor correspondiente al usuario autenticado.</pos>
        Profesor obtenerMiInformacion();

        /// <summary>
        /// Crea un nuevo capítulo dentro de la estructura de un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número secuencial del capítulo (mayor que 0 y único dentro del curso).</param>
        /// <param name="titulo">Título descriptivo del capítulo.</param>
        /// <pre>El curso debe existir, el profesor actual debe impartirlo, numero > 0, titulo no vacío y no debe existir otro capítulo con el mismo número en ese curso.</pre>
        /// <pos>El nuevo capítulo queda añadido a la estructura del curso y persistido.</pos>
        void crearCapitulo(string codigoCurso, int numero, string titulo);

        /// <summary>
        /// Modifica el título de un capítulo existente en un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número identificador del capítulo a modificar.</param>
        /// <param name="nuevoTitulo">Nuevo título descriptivo del capítulo.</param>
        /// <pre>El profesor actual debe impartir el curso, el capítulo debe existir y nuevoTitulo no puede estar vacío.</pre>
        /// <pos>El título del capítulo queda actualizado y persistido.</pos>
        void modificarCapitulo(string codigoCurso, int numero, string nuevoTitulo);

        /// <summary>
        /// Elimina un capítulo y sus materiales asociados de un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número identificador del capítulo a eliminar.</param>
        /// <pre>El profesor actual debe impartir el curso y el capítulo debe existir en dicho curso.</pre>
        /// <pos>El capítulo y todos sus materiales asociados son eliminados del curso y de la persistencia.</pos>
        void eliminarCapitulo(string codigoCurso, int numero);

        /// <summary>
        /// Obtiene todos los capítulos de un curso impartido por el profesor actual, ordenados por número.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El curso debe existir y el profesor actual debe impartirlo.</pre>
        /// <pos>Retorna una lista ordenada de los objetos Capitulo pertenecientes al curso.</pos>
        List<Capitulo> consultarCapitulos(string codigoCurso);


        /// <summary>
        /// Añade un nuevo material didáctico a un capítulo de un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo donde se ubicará el material.</param>
        /// <param name="descripcion">Descripción del contenido del material.</param>
        /// <param name="disponible">Indica si el material está disponible (true) o no (false) para los alumnos.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material (único dentro del capítulo).</param>
        /// <param name="formato">Formato del archivo perteneciente a la enumeración FormatoArchivo (Pdf, Mp4, Mp3, Jpg).</param>
        /// <pre>El profesor actual debe impartir el curso, el capítulo debe existir, nombreArchivo y descripcion no pueden estar vacíos y no debe existir otro material con el mismo nombreArchivo en ese capítulo.</pre>
        /// <pos>El material queda registrado, vinculado al capítulo y persistido.</pos>
        void anadirMaterial(string codigoCurso, int numeroCapitulo, string descripcion, bool disponible, string nombreArchivo, FormatoArchivo formato);

        /// <summary>
        /// Modifica la descripción y disponibilidad de un material existente en un capítulo.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo que identifica al material dentro del capítulo.</param>
        /// <param name="descripcion">Nueva descripción del material.</param>
        /// <param name="disponible">Nuevo estado de disponibilidad para los alumnos.</param>
        /// <pre>El profesor actual debe impartir el curso, y tanto el capítulo como el material indicado deben existir.</pre>
        /// <pos>La descripción y la disponibilidad del material quedan actualizadas y persistidas.</pos>
        void modificarMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo, string descripcion, bool disponible);

        /// <summary>
        /// Cambia únicamente la disponibilidad de un material para los alumnos del curso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo que identifica al material.</param>
        /// <param name="disponible">Nuevo valor booleano de disponibilidad.</param>
        /// <pre>El profesor actual debe impartir el curso y el material debe existir en el capítulo indicado.</pre>
        /// <pos>El estado de disponibilidad del material se actualiza y se persiste.</pos>
        void cambiarDisponibilidadMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo, bool disponible);

        /// <summary>
        /// Elimina un material didáctico de un capítulo de un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo que identifica al material a eliminar.</param>
        /// <pre>El profesor actual debe impartir el curso y el material debe existir en el capítulo indicado.</pre>
        /// <pos>El material es eliminado del capítulo y de la persistencia.</pos>
        void eliminarMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo);

        /// <summary>
        /// Obtiene todos los materiales (disponibles y no disponibles) de un capítulo concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <pre>El profesor actual debe impartir el curso y el capítulo debe existir.</pre>
        /// <pos>Retorna una lista con todos los objetos Material asociados al capítulo.</pos>
        List<Material> consultarMaterialesDeCapitulo(string codigoCurso, int numeroCapitulo);
    }

}
