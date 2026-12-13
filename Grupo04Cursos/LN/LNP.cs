using System;
using System.Collections.Generic;
using ILN;
using LN_A;
using LN_C;
using LN_P;
using MD;
using Persistencia;

namespace LN
{
    /// <summary>
    /// Implementación de la Lógica de Negocio para el rol Profesor.
    /// Hereda las operaciones comunes de LNE y delega las operaciones exclusivas del profesor en LNPA, LNPP y LNPC.
    /// </summary>
    public class LNP : LNE, ILNP
    {
        private readonly LNPA lnProfesorAlumno;
        private readonly LNPP lnProfesorPropio;
        private readonly LNPC lnProfesorCurso;

        /// <summary>
        /// Obtiene el profesor autenticado en la sesión actual.
        /// </summary>
        /// <pre>La instancia debe haberse construido con un Profesor válido.</pre>
        /// <pos>Devuelve la instancia de Profesor correspondiente al trabajador actual.</pos>
        public Profesor ProfesorActual
        {
            get { return (Profesor)this.EmpleadoActual; }
        }

        /// <summary>
        /// Inicializa la lógica de negocio para un profesor autenticado.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <param name="profesor">Instancia del profesor que ha iniciado sesión.</param>
        /// <pre>persistencia y profesor no deben ser null.</pre>
        /// <pos>Quedan inicializados los módulos especializados LNPA, LNPP y LNPC asociados al profesor.</pos>
        public LNP(IPersistencia persistencia, Profesor profesor)
            : this(persistencia, profesor, new LNPA(persistencia), new LNPP(persistencia), new LNPC(persistencia))
        {
        }

        /// <summary>
        /// Constructor privado auxiliar que inicializa los servicios de negocio del profesor con una persistencia ya validada.
        /// </summary>
        /// <param name="persistencia">Instancia validada de <see cref="IPersistencia"/>.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>Inicializa las fachadas internas de lógica de negocio específicas del rol profesor.</pos>
        private LNP(IPersistencia persistencia, Profesor profesor, LNPA lnPA, LNPP lnPP, LNPC lnPC)
            : base(persistencia, profesor, lnPA, lnPP, lnPC)
        {
            if (profesor == null)
                throw new ArgumentNullException(nameof(profesor));

            this.lnProfesorAlumno = lnPA;
            this.lnProfesorPropio = lnPP;
            this.lnProfesorCurso = lnPC;
        }

        /// <summary>
        /// Obtiene la información actualizada del profesor autenticado.
        /// </summary>
        /// <pre>El profesor debe haber iniciado sesión en el sistema.</pre>
        /// <pos>Devuelve el objeto Profesor correspondiente al usuario actual.</pos>
        public Profesor obtenerMiInformacion()
        {
            return lnProfesorPropio.ObtenerMiInformacion(this.ProfesorActual);
        }

        /// <summary>
        /// Crea un nuevo capítulo en un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número único del capítulo dentro del curso (mayor que 0).</param>
        /// <param name="titulo">Título descriptivo del capítulo.</param>
        /// <pre>El profesor actual debe impartir el curso, numero > 0, titulo no vacío y no debe existir otro capítulo con el mismo número en ese curso.</pre>
        /// <pos>El capítulo queda añadido al curso y persistido.</pos>
        public void crearCapitulo(string codigoCurso, int numero, string titulo)
        {
            lnProfesorCurso.CrearCapitulo(codigoCurso, numero, titulo, this.ProfesorActual);
        }

        /// <summary>
        /// Modifica el título de un capítulo existente en un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número del capítulo a modificar.</param>
        /// <param name="nuevoTitulo">Nuevo título del capítulo.</param>
        /// <pre>El profesor actual debe impartir el curso, el capítulo debe existir y nuevoTitulo no debe estar vacío.</pre>
        /// <pos>El título del capítulo queda actualizado y persistido.</pos>
        public void modificarCapitulo(string codigoCurso, int numero, string nuevoTitulo)
        {
            lnProfesorCurso.ModificarCapitulo(codigoCurso, numero, nuevoTitulo, this.ProfesorActual);
        }

        /// <summary>
        /// Elimina un capítulo y sus materiales asociados de un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número del capítulo a eliminar.</param>
        /// <pre>El profesor actual debe impartir el curso y el capítulo debe existir en el curso.</pre>
        /// <pos>El capítulo y todos sus materiales asociados son eliminados.</pos>
        public void eliminarCapitulo(string codigoCurso, int numero)
        {
            lnProfesorCurso.EliminarCapitulo(codigoCurso, numero, this.ProfesorActual);
        }

        /// <summary>
        /// Consulta todos los capítulos ordenados de un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El curso debe existir y el profesor actual debe impartirlo.</pre>
        /// <pos>Devuelve la lista ordenada de capítulos del curso.</pos>
        public List<Capitulo> consultarCapitulos(string codigoCurso)
        {
            return lnProfesorCurso.ConsultarCapitulos(codigoCurso, this.ProfesorActual);
        }

        /// <summary>
        /// Añade un nuevo material didáctico a un capítulo de un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo destino.</param>
        /// <param name="descripcion">Descripción del material.</param>
        /// <param name="disponible">Indica si el material es visible para los alumnos.</param>
        /// <param name="nombreArchivo">Nombre único del archivo dentro del capítulo.</param>
        /// <param name="formato">Formato permitido del archivo (Pdf, Mp4, Mp3, Jpg).</param>
        /// <pre>El profesor actual debe impartir el curso, el capítulo debe existir y nombreArchivo no debe estar duplicado en dicho capítulo.</pre>
        /// <pos>El material queda añadido al capítulo y persistido.</pos>
        public void anadirMaterial(string codigoCurso, int numeroCapitulo, string descripcion, bool disponible, string nombreArchivo, FormatoArchivo formato)
        {
            lnProfesorCurso.AnadirMaterial(codigoCurso, numeroCapitulo, descripcion, disponible, nombreArchivo, formato, this.ProfesorActual);
        }

        /// <summary>
        /// Modifica la descripción y la disponibilidad de un material existente.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material a modificar.</param>
        /// <param name="descripcion">Nueva descripción del material.</param>
        /// <param name="disponible">Nuevo estado de disponibilidad para los alumnos.</param>
        /// <pre>El profesor actual debe impartir el curso y el material debe existir en el capítulo indicado.</pre>
        /// <pos>Los datos del material quedan actualizados y persistidos.</pos>
        public void modificarMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo, string descripcion, bool disponible)
        {
            lnProfesorCurso.ModificarMaterial(codigoCurso, numeroCapitulo, nombreArchivo, descripcion, disponible, this.ProfesorActual);
        }

        /// <summary>
        /// Cambia únicamente la disponibilidad de un material para los alumnos del curso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material.</param>
        /// <param name="disponible">Nuevo valor de disponibilidad.</param>
        /// <pre>El profesor actual debe impartir el curso y el material debe existir en el capítulo.</pre>
        /// <pos>La disponibilidad del material se actualiza y se persiste.</pos>
        public void cambiarDisponibilidadMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo, bool disponible)
        {
            lnProfesorCurso.CambiarDisponibilidadMaterial(codigoCurso, numeroCapitulo, nombreArchivo, disponible, this.ProfesorActual);
        }

        /// <summary>
        /// Elimina un material de un capítulo perteneciente a un curso impartido por el profesor actual.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material a eliminar.</param>
        /// <pre>El profesor actual debe impartir el curso y el material debe existir en el capítulo.</pre>
        /// <pos>El material queda eliminado del capítulo y de la persistencia.</pos>
        public void eliminarMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo)
        {
            lnProfesorCurso.EliminarMaterial(codigoCurso, numeroCapitulo, nombreArchivo, this.ProfesorActual);
        }

        /// <summary>
        /// Obtiene todos los materiales (disponibles y no disponibles) de un capítulo concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <pre>El profesor actual debe impartir el curso y el capítulo debe existir.</pre>
        /// <pos>Devuelve la lista completa de materiales del capítulo.</pos>
        public List<Material> consultarMaterialesDeCapitulo(string codigoCurso, int numeroCapitulo)
        {
            return lnProfesorCurso.ConsultarMaterialesDeCapitulo(codigoCurso, numeroCapitulo, this.ProfesorActual);
        }
    }
}