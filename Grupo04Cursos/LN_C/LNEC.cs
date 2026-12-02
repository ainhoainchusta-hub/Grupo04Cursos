using System;
using System.Collections.Generic;
using MD;
using Persistencia;

namespace LN_C
{
    /// <summary>
    /// Lógica de negocio base para consultas y filtrado de cursos accesibles por cualquier empleado autenticado.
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
        /// Obtiene la información detallada de un curso concreto si el empleado tiene acceso a él.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="empleado">Empleado autenticado que solicita la consulta.</param>
        /// <pre>codigoCurso no debe estar vacío y empleado no debe ser null.</pre>
        /// <pos>Devuelve el objeto Curso correspondiente o null si no existe; lanza InvalidOperationException si el empleado no tiene acceso.</pos>
        public Curso ConsultarCurso(string codigoCurso, Empleado empleado)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado));

            Curso curso = persistencia.ReadCurso(codigoCurso);
            if (curso == null)
                return null;

            ValidarAccesoLectura(curso, empleado);
            return curso;
        }

        /// <summary>
        /// Obtiene el estado concreto de habilitación de un curso accesible por el empleado.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="empleado">Empleado autenticado que solicita la consulta.</param>
        /// <pre>El curso debe existir en el sistema y ser accesible por el empleado.</pre>
        /// <pos>Devuelve true si el curso está habilitado o false si está deshabilitado.</pos>
        public bool ObtenerEstadoCurso(string codigoCurso, Empleado empleado)
        {
            Curso curso = ConsultarCurso(codigoCurso, empleado);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            return curso.Habilitado;
        }

        /// <summary>
        /// Obtiene el listado de cursos visibles para el empleado según su rol.
        /// </summary>
        /// <param name="empleado">Empleado autenticado en la sesión.</param>
        /// <pre>El parámetro empleado no debe ser null.</pre>
        /// <pos>Devuelve todos los cursos si es Gestor o únicamente los que imparte si es Profesor.</pos>
        public virtual List<Curso> ObtenerCursos(Empleado empleado)
        {
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado));

            if (empleado is Gestor)
                return persistencia.ReadAllCursos();

            if (empleado is Profesor)
                return persistencia.ReadCursosDeProfesor(empleado.Login);

            throw new InvalidOperationException("Rol de empleado no reconocido.");
        }

        /// <summary>
        /// Obtiene un listado filtrado de cursos accesibles por el empleado mediante un predicado.
        /// </summary>
        /// <param name="criterio">Predicado que define la condición de filtrado.</param>
        /// <param name="empleado">Empleado autenticado en la sesión.</param>
        /// <pre>criterio y empleado no deben ser null.</pre>
        /// <pos>Devuelve una lista con los cursos accesibles que cumplen el criterio indicado.</pos>
        public List<Curso> FiltrarCursos(Predicate<Curso> criterio, Empleado empleado)
        {
            if (criterio == null)
                throw new ArgumentNullException(nameof(criterio));
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado));

            List<Curso> cursosAccesibles = ObtenerCursos(empleado);
            return cursosAccesibles.FindAll(criterio);
        }

        /// <summary>
        /// Obtiene los materiales marcados como disponibles para alumnos de un curso concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="empleado">Empleado autenticado que solicita la consulta.</param>
        /// <pre>El curso debe existir y ser accesible por el empleado.</pre>
        /// <pos>Devuelve la lista de objetos Material cuya propiedad Disponible es true.</pos>
        public List<Material> ConsultarMaterialesDisponibles(string codigoCurso, Empleado empleado)
        {
            Curso curso = ConsultarCurso(codigoCurso, empleado);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            return curso.ObtenerMaterialesDisponibles();
        }

        /// <summary>
        /// Valida si el empleado tiene permiso de lectura sobre el curso indicado.
        /// </summary>
        /// <param name="curso">Curso a consultar.</param>
        /// <param name="empleado">Empleado que solicita el acceso.</param>
        /// <pre>curso y empleado no deben ser null.</pre>
        /// <pos>Finaliza normalmente si tiene acceso; lanza InvalidOperationException en caso contrario.</pos>
        protected virtual void ValidarAccesoLectura(Curso curso, Empleado empleado)
        {
            if (empleado is Profesor && !curso.ImparteProfesor(empleado.Login))
                throw new InvalidOperationException("Un profesor solo puede acceder a la información de los cursos que imparte.");
        }
    }
}