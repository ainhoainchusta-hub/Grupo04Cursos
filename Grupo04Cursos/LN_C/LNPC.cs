using System;
using System.Collections.Generic;
using MD;
using Persistencia;

namespace LN_C
{
    /// <summary>
    /// Lógica de negocio de cursos específica para el rol Profesor.
    /// Permite consultar únicamente los cursos impartidos y gestionar su estructura de capítulos y materiales.
    /// </summary>
    public class LNPC : LNEC
    {
        /// <summary>
        /// Inicializa el módulo de cursos para el rol Profesor.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para ejecutar operaciones de profesor sobre cursos.</pos>
        public LNPC(IPersistencia persistencia) : base(persistencia)
        {
        }

        /// <summary>
        /// Obtiene únicamente los cursos que imparte el profesor autenticado.
        /// </summary>
        /// <param name="empleado">Profesor autenticado en la sesión.</param>
        /// <pre>El parámetro empleado no debe ser null.</pre>
        /// <pos>Devuelve la lista de cursos asignados al profesor.</pos>
        public override List<Curso> ObtenerCursos(Empleado empleado)
        {
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado));

            return persistencia.ReadCursosDeProfesor(empleado.Login);
        }

        /// <summary>
        /// Verifica que el profesor imparta el curso al que intenta acceder.
        /// </summary>
        /// <param name="curso">Curso a consultar.</param>
        /// <param name="empleado">Profesor que solicita el acceso.</param>
        /// <pre>curso y empleado no deben ser null.</pre>
        /// <pos>Finaliza normalmente si imparte el curso; lanza InvalidOperationException en caso contrario.</pos>
        protected override void ValidarAccesoLectura(Curso curso, Empleado empleado)
        {
            if (!curso.ImparteProfesor(empleado.Login))
                throw new InvalidOperationException("Solo puede acceder a la información de los cursos que imparte.");
        }

        /// <summary>
        /// Crea un nuevo capítulo dentro de un curso impartido por el profesor.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número único del capítulo dentro del curso (mayor que 0).</param>
        /// <param name="titulo">Título descriptivo del capítulo.</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>El curso debe existir, el profesor debe impartirlo, numero mayor que 0, titulo no vacío y el número no debe estar repetido en el curso.</pre>
        /// <pos>El capítulo queda añadido al curso y persistido.</pos>
        public void CrearCapitulo(string codigoCurso, int numero, string titulo, Profesor profesor)
        {
            if (numero <= 0)
                throw new ArgumentOutOfRangeException(nameof(numero), "El número de capítulo debe ser mayor que 0.");
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título del capítulo es obligatorio.", nameof(titulo));

            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            if (curso.ExisteCapitulo(numero))
                throw new InvalidOperationException("Ya existe un capítulo con ese número en el curso.");

            Capitulo nuevoCapitulo = new Capitulo(numero, titulo);
            curso.AgregarCapitulo(nuevoCapitulo);
            persistencia.CreateCapitulo(codigoCurso, nuevoCapitulo);
        }

        /// <summary>
        /// Modifica el título de un capítulo existente en un curso impartido por el profesor.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número del capítulo a modificar.</param>
        /// <param name="nuevoTitulo">Nuevo título del capítulo.</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>El profesor debe impartir el curso, el capítulo debe existir y nuevoTitulo no debe estar vacío.</pre>
        /// <pos>El título del capítulo queda actualizado y persistido.</pos>
        public void ModificarCapitulo(string codigoCurso, int numero, string nuevoTitulo, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(nuevoTitulo))
                throw new ArgumentException("El nuevo título del capítulo no puede estar vacío.", nameof(nuevoTitulo));

            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            Capitulo capitulo = curso.ObtenerCapitulo(numero);
            if (capitulo == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            curso.ModificarCapitulo(numero, nuevoTitulo);
            persistencia.UpdateCapitulo(codigoCurso, capitulo);
        }

        /// <summary>
        /// Elimina un capítulo y sus materiales asociados de un curso impartido por el profesor.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numero">Número del capítulo a eliminar.</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>El profesor debe impartir el curso y el capítulo debe existir en el mismo.</pre>
        /// <pos>El capítulo y sus materiales quedan eliminados del curso y de la persistencia.</pos>
        public void EliminarCapitulo(string codigoCurso, int numero, Profesor profesor)
        {
            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            if (!curso.ExisteCapitulo(numero))
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            curso.EliminarCapitulo(numero);
            persistencia.DeleteCapitulo(codigoCurso, numero);
        }

        /// <summary>
        /// Obtiene todos los capítulos ordenados por número de un curso impartido por el profesor.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="profesor">Profesor autenticado que solicita la consulta.</param>
        /// <pre>El curso debe existir y ser impartido por el profesor.</pre>
        /// <pos>Devuelve la lista ordenada de capítulos del curso.</pos>
        public List<Capitulo> ConsultarCapitulos(string codigoCurso, Profesor profesor)
        {
            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);
            return curso.ObtenerCapitulosOrdenados();
        }

        /// <summary>
        /// Añade un nuevo material didáctico a un capítulo de un curso impartido por el profesor.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo destino.</param>
        /// <param name="descripcion">Descripción del material.</param>
        /// <param name="disponible">Indica si el material es visible para los alumnos.</param>
        /// <param name="nombreArchivo">Nombre único del archivo dentro del capítulo.</param>
        /// <param name="formato">Formato permitido del archivo (pdf, mp4, mp3, jpg).</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>El profesor debe impartir el curso, el capítulo debe existir, descripcion y nombreArchivo no vacíos, y nombreArchivo no duplicado en el capítulo.</pre>
        /// <pos>El material queda añadido al capítulo y persistido.</pos>
        public void AnadirMaterial(string codigoCurso, int numeroCapitulo, string descripcion, bool disponible, string nombreArchivo, FormatoArchivo formato, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción del material es obligatoria.", nameof(descripcion));
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                throw new ArgumentException("El nombre del archivo es obligatorio.", nameof(nombreArchivo));

            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            Capitulo capitulo = curso.ObtenerCapitulo(numeroCapitulo);
            if (capitulo == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            if (capitulo.ExisteMaterial(nombreArchivo))
                throw new InvalidOperationException("Ya existe un material con ese nombre de archivo en este capítulo.");

            Material nuevoMaterial = new Material(descripcion, disponible, nombreArchivo, formato);
            curso.AnadirMaterialACapitulo(numeroCapitulo, nuevoMaterial);
            persistencia.CreateMaterial(codigoCurso, numeroCapitulo, nuevoMaterial);
        }

        /// <summary>
        /// Modifica la descripción y disponibilidad de un material existente en un capítulo.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material a modificar.</param>
        /// <param name="descripcion">Nueva descripción del material.</param>
        /// <param name="disponible">Nuevo estado de disponibilidad para los alumnos.</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>El profesor debe impartir el curso, el capítulo y el material deben existir y descripcion no debe estar vacía.</pre>
        /// <pos>Los datos del material quedan actualizados y persistidos.</pos>
        public void ModificarMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo, string descripcion, bool disponible, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                throw new ArgumentException("El nombre del archivo no puede estar vacío.", nameof(nombreArchivo));
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción del material no puede estar vacía.", nameof(descripcion));

            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            Capitulo capitulo = curso.ObtenerCapitulo(numeroCapitulo);
            if (capitulo == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            Material material = capitulo.ObtenerMaterial(nombreArchivo);
            if (material == null)
                throw new InvalidOperationException("No existe ningún material con ese nombre de archivo en el capítulo.");

            curso.ModificarMaterialDeCapitulo(numeroCapitulo, nombreArchivo, descripcion, disponible);
            persistencia.UpdateMaterial(codigoCurso, numeroCapitulo, material);
        }

        /// <summary>
        /// Cambia únicamente la disponibilidad de un material para los alumnos del curso.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material.</param>
        /// <param name="disponible">Nuevo estado de disponibilidad.</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>El profesor debe impartir el curso y el material debe existir en el capítulo indicado.</pre>
        /// <pos>El estado de disponibilidad del material se actualiza y se persiste.</pos>
        public void CambiarDisponibilidadMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo, bool disponible, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                throw new ArgumentException("El nombre del archivo no puede estar vacío.", nameof(nombreArchivo));

            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            Capitulo capitulo = curso.ObtenerCapitulo(numeroCapitulo);
            if (capitulo == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            Material material = capitulo.ObtenerMaterial(nombreArchivo);
            if (material == null)
                throw new InvalidOperationException("No existe ningún material con ese nombre de archivo en el capítulo.");

            capitulo.CambiarDisponibilidadMaterial(nombreArchivo, disponible);
            persistencia.UpdateMaterial(codigoCurso, numeroCapitulo, material);
        }

        /// <summary>
        /// Elimina un material de un capítulo de un curso impartido por el profesor.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material a eliminar.</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>El profesor debe impartir el curso y el material debe existir en el capítulo indicado.</pre>
        /// <pos>El material queda eliminado del capítulo y de la persistencia.</pos>
        public void EliminarMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                throw new ArgumentException("El nombre del archivo no puede estar vacío.", nameof(nombreArchivo));

            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            Capitulo capitulo = curso.ObtenerCapitulo(numeroCapitulo);
            if (capitulo == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            if (!capitulo.ExisteMaterial(nombreArchivo))
                throw new InvalidOperationException("No existe ningún material con ese nombre de archivo en el capítulo.");

            curso.EliminarMaterialDeCapitulo(numeroCapitulo, nombreArchivo);
            persistencia.DeleteMaterial(codigoCurso, numeroCapitulo, nombreArchivo);
        }

        /// <summary>
        /// Obtiene todos los materiales (disponibles y no disponibles) de un capítulo concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <param name="profesor">Profesor autenticado que solicita la consulta.</param>
        /// <pre>El profesor debe impartir el curso y el capítulo debe existir.</pre>
        /// <pos>Devuelve la lista completa de materiales del capítulo.</pos>
        public List<Material> ConsultarMaterialesDeCapitulo(string codigoCurso, int numeroCapitulo, Profesor profesor)
        {
            Curso curso = ObtenerCursoValidandoProfesor(codigoCurso, profesor);

            Capitulo capitulo = curso.ObtenerCapitulo(numeroCapitulo);
            if (capitulo == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            return new List<Material>(capitulo.Materiales);
        }

        /// <summary>
        /// Recupera un curso verificando que exista y que sea impartido por el profesor indicado.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="profesor">Profesor autenticado que solicita la operación.</param>
        /// <pre>codigoCurso no debe estar vacío y profesor no debe ser null.</pre>
        /// <pos>Devuelve el objeto Curso si existe y es impartido por el profesor; en caso contrario, lanza una excepción.</pos>
        private Curso ObtenerCursoValidandoProfesor(string codigoCurso, Profesor profesor)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (profesor == null)
                throw new ArgumentNullException(nameof(profesor));

            Curso curso = persistencia.ReadCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            if (!curso.ImparteProfesor(profesor.Login))
                throw new InvalidOperationException("Solo los profesores asignados a este curso pueden gestionar su contenido.");

            return curso;
        }
    }
}