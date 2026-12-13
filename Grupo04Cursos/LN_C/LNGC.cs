using System;
using System.Collections.Generic;
using MD;
using Persistencia;

namespace LN_C
{
    /// <summary>
    /// Lógica de negocio de cursos específica para el rol Gestor.
    /// Gestiona altas, bajas, habilitación/deshabilitación y cálculo de rentabilidad de cursos.
    /// </summary>
    public class LNGC : LNEC
    {
        /// <summary>
        /// Inicializa el módulo de cursos para el rol Gestor.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para ejecutar operaciones de gestor sobre cursos.</pos>
        public LNGC(IPersistencia persistencia) : base(persistencia)
        {
        }

        /// <summary>
        /// Obtiene todos los cursos registrados en el sistema (acceso global del gestor).
        /// </summary>
        /// <param name="empleado">Gestor autenticado en la sesión.</param>
        /// <pre>El parámetro empleado no debe ser null.</pre>
        /// <pos>Devuelve la lista completa de cursos del sistema.</pos>
        public override List<Curso> ObtenerCursos(Empleado empleado)
        {
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado));

            return persistencia.ReadAllCursos();
        }

        /// <summary>
        /// Permite el acceso de lectura global a cualquier curso para el rol Gestor.
        /// </summary>
        /// <param name="curso">Curso a consultar.</param>
        /// <param name="empleado">Gestor que solicita la consulta.</param>
        /// <pre>curso y empleado no deben ser null.</pre>
        /// <pos>Permite el acceso de consulta sin restricciones para el rol Gestor.</pos>
        protected override void ValidarAccesoLectura(Curso curso, Empleado empleado)
        {
        }

        /// <summary>
        /// Da de alta un nuevo curso bajo la responsabilidad del gestor actual y con un profesor inicial asignado.
        /// </summary>
        /// <param name="codigo">Código identificador único del curso.</param>
        /// <param name="titulo">Título descriptivo del curso.</param>
        /// <param name="numeroHoras">Número total de horas lectivas (mayor que 0).</param>
        /// <param name="precio">Precio económico del curso (mayor o igual que 0).</param>
        /// <param name="loginProfesorInicial">Login del profesor dado de alta que impartirá inicialmente el curso.</param>
        /// <param name="gestor">Gestor responsable que da de alta el curso.</param>
        /// <pre>El código no debe existir previamente, el profesor inicial debe estar dado de alta, numeroHoras > 0, precio >= 0 y gestor no debe ser null.</pre>
        /// <pos>El curso queda persistido junto con su gestor responsable y su profesor inicial.</pos>
        public void DarAltaCurso(string codigo, string titulo, int numeroHoras, double precio, string loginProfesorInicial, Gestor gestor)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código del curso es obligatorio.", nameof(codigo));
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título del curso es obligatorio.", nameof(titulo));
            if (numeroHoras <= 0)
                throw new ArgumentOutOfRangeException(nameof(numeroHoras), "El número de horas debe ser mayor que 0.");
            if (precio < 0)
                throw new ArgumentOutOfRangeException(nameof(precio), "El precio no puede ser negativo.");
            if (string.IsNullOrWhiteSpace(loginProfesorInicial))
                throw new ArgumentException("Debe indicar un profesor inicial para el curso.", nameof(loginProfesorInicial));
            if (gestor == null)
                throw new ArgumentNullException(nameof(gestor));

            if (persistencia.ReadCurso(codigo) != null)
                throw new InvalidOperationException("Ya existe un curso registrado con ese código.");

            Profesor profesorInicial = persistencia.ReadEmpleado(loginProfesorInicial) as Profesor;
            if (profesorInicial == null)
                throw new InvalidOperationException("El profesor inicial debe estar previamente dado de alta en el sistema.");

            Curso nuevoCurso = new Curso(codigo, titulo, numeroHoras, precio, gestor, profesorInicial);
            persistencia.Create(nuevoCurso);
        }

        /// <summary>
        /// Da de baja un curso existente del que el gestor es responsable.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a eliminar.</param>
        /// <param name="gestor">Gestor autenticado que solicita la baja.</param>
        /// <pre>El curso debe existir y el gestor debe ser su gestor responsable.</pre>
        /// <pos>El curso, sus capítulos, materiales y relaciones asociadas quedan eliminados de la persistencia.</pos>
        public void DarBajaCurso(string codigoCurso, Gestor gestor)
        {
            Curso curso = ObtenerCursoValidandoGestor(codigoCurso, gestor);
            persistencia.DeleteCurso(curso.Codigo);
        }

        /// <summary>
        /// Habilita un curso del que el gestor es responsable.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="gestor">Gestor autenticado que solicita la habilitación.</param>
        /// <pre>El curso debe existir, estar deshabilitado y pertenecer al gestor indicado.</pre>
        /// <pos>El estado de habilitación pasa a true y se actualiza en persistencia.</pos>
        public void HabilitarCurso(string codigoCurso, Gestor gestor)
        {
            Curso curso = ObtenerCursoValidandoGestor(codigoCurso, gestor);

            if (curso.Habilitado)
                throw new InvalidOperationException("El curso ya se encuentra habilitado.");

            curso.Habilitar(gestor);
            persistencia.Update(curso);
        }

        /// <summary>
        /// Deshabilita un curso del que el gestor es responsable.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <param name="gestor">Gestor autenticado que solicita la deshabilitación.</param>
        /// <pre>El curso debe existir, estar habilitado y pertenecer al gestor indicado.</pre>
        /// <pos>El estado de habilitación pasa a false y se actualiza en persistencia.</pos>
        public void DeshabilitarCurso(string codigoCurso, Gestor gestor)
        {
            Curso curso = ObtenerCursoValidandoGestor(codigoCurso, gestor);

            if (!curso.Habilitado)
                throw new InvalidOperationException("El curso ya se encuentra deshabilitado.");

            curso.Deshabilitar(gestor);
            persistencia.Update(curso);
        }

        /// <summary>
        /// Calcula la rentabilidad económica de un curso existente.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El codigoCurso no debe estar vacío y el curso debe existir en el sistema.</pre>
        /// <pos>Devuelve el resultado de calcular la rentabilidad económica del curso.</pos>
        public double CalcularRentabilidadCurso(string codigoCurso)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));

            Curso curso = persistencia.ReadCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            return curso.CalcularRentabilidad();
        }

        /// <summary>
        /// Recupera un curso por su código y verifica que exista y que el gestor activo sea su responsable.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso a validar.</param>
        /// <param name="gestor">Instancia del <see cref="Gestor"/> que solicita la operación.</param>
        /// <pre>codigoCurso debe estar inicializado y gestor no debe ser null.</pre>
        /// <pos>Devuelve el objeto <see cref="Curso"/> si existe y pertenece al gestor; en caso contrario lanza <see cref="InvalidOperationException"/>.</pos>
        private Curso ObtenerCursoValidandoGestor(string codigoCurso, Gestor gestor)
        {
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (gestor == null)
                throw new ArgumentNullException(nameof(gestor));

            Curso curso = persistencia.ReadCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            if (!curso.EsGestorResponsable(gestor.Login))
                throw new InvalidOperationException("Solo el gestor responsable del curso puede realizar esta operación.");

            return curso;
        }
    }
}