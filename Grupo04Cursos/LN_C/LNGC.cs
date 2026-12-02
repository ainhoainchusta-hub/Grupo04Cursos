using System;
using System.Collections.Generic;
using CapaPersistencia;
using MD;

namespace LN_C
{
    /// <summary>
    /// Lógica de negocio base para consultas y filtrado de cursos accesibles por cualquier trabajador autenticado.
    /// </summary>
    public class LNEC
    {
        protected readonly IPersistencia persistencia;

        /// <summary>
        /// Inicializa el módulo de lógica de negocio de cursos con la persistencia inyectada.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para operar contra la persistencia.</pos>
        public LNEC(IPersistencia persistencia)
        {
            if (persistencia == null)
                throw new ArgumentNullException(nameof(persistencia));

            this.persistencia = persistencia;
        }

        /// <summary>
        /// Obtiene la información detallada de un curso concreto si el trabajador tiene acceso a él.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="trabajador">Trabajador autenticado que solicita la consulta.</param>
        /// <pre>codigoCurso no debe estar vacío y trabajador no debe ser null.</pre>
        /// <pos>Devuelve el objeto Curso correspondiente o null si no existe; lanza InvalidOperationException si el trabajador no tiene acceso.</pos>
        public Curso ConsultarCurso(string codigoCurso, Trabajador trabajador)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (trabajador == null)
                throw new ArgumentNullException(nameof(trabajador));

            Curso curso = persistencia.obtenerCurso(codigoCurso);
            if (curso == null)
                return null;

            ValidarAccesoLectura(curso, trabajador);
            return curso;
        }

        /// <summary>
        /// Obtiene el estado concreto de habilitación de un curso accesible por el trabajador.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="trabajador">Trabajador autenticado que solicita la consulta.</param>
        /// <pre>El curso debe existir en el sistema y ser accesible por el trabajador.</pre>
        /// <pos>Devuelve true si el curso está habilitado o false si está deshabilitado.</pos>
        public bool ObtenerEstadoCurso(string codigoCurso, Trabajador trabajador)
        {
            Curso curso = ConsultarCurso(codigoCurso, trabajador);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            return curso.Habilitado;
        }

        /// <summary>
        /// Obtiene el listado de cursos visibles para el trabajador según su rol.
        /// </summary>
        /// <param name="trabajador">Trabajador autenticado en la sesión.</param>
        /// <pre>El parámetro trabajador no debe ser null.</pre>
        /// <pos>Devuelve todos los cursos si es Gestor o únicamente los que imparte si es Profesor.</pos>
        public virtual List<Curso> ObtenerCursos(Trabajador trabajador)
        {
            if (trabajador == null)
                throw new ArgumentNullException(nameof(trabajador));

            if (trabajador is Gestor)
                return persistencia.obtenerTodosLosCursos();

            if (trabajador is Profesor)
                return persistencia.obtenerCursosDeProfesor(trabajador.Login);

            throw new InvalidOperationException("Rol de trabajador no reconocido.");
        }

        /// <summary>
        /// Obtiene un listado filtrado de cursos accesibles por el trabajador mediante un predicado.
        /// </summary>
        /// <param name="criterio">Predicado que define la condición de filtrado.</param>
        /// <param name="trabajador">Trabajador autenticado en la sesión.</param>
        /// <pre>criterio y trabajador no deben ser null.</pre>
        /// <pos>Devuelve una lista con los cursos accesibles que cumplen el criterio indicado.</pos>
        public List<Curso> FiltrarCursos(Predicate<Curso> criterio, Trabajador trabajador)
        {
            if (criterio == null)
                throw new ArgumentNullException(nameof(criterio));
            if (trabajador == null)
                throw new ArgumentNullException(nameof(trabajador));

            List<Curso> cursosAccesibles = ObtenerCursos(trabajador);
            return cursosAccesibles.FindAll(criterio);
        }

        /// <summary>
        /// Obtiene los materiales marcados como disponibles para alumnos de un curso concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="trabajador">Trabajador autenticado que solicita la consulta.</param>
        /// <pre>El curso debe existir y ser accesible por el trabajador.</pre>
        /// <pos>Devuelve la lista de objetos Material cuya propiedad Disponible es true.</pos>
        public List<Material> ConsultarMaterialesDisponibles(string codigoCurso, Trabajador trabajador)
        {
            Curso curso = ConsultarCurso(codigoCurso, trabajador);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            return curso.ObtenerMaterialesDisponibles();
        }

        /// <summary>
        /// Valida si el trabajador tiene permiso de lectura sobre el curso indicado.
        /// </summary>
        /// <param name="curso">Curso a consultar.</param>
        /// <param name="trabajador">Trabajador que solicita el acceso.</param>
        /// <pre>curso y trabajador no deben ser null.</pre>
        /// <pos>Finaliza normalmente si tiene acceso; lanza InvalidOperationException en caso contrario.</pos>
        protected virtual void ValidarAccesoLectura(Curso curso, Trabajador trabajador)
        {
            if (trabajador is Profesor && !curso.ImparteProfesor(trabajador.Login))
                throw new InvalidOperationException("Un profesor solo puede acceder a la información de los cursos que imparte.");
        }
    }
}

