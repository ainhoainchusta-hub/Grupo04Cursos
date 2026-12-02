using System;
using System.Collections.Generic;
using CapaPersistencia;
using MD;

namespace LN_P
{
    /// <summary>
    /// Lógica de negocio de profesores específica para el rol Gestor.
    /// Gestiona altas, bajas, consultas y asignaciones de profesores a cursos.
    /// </summary>
    public class LNGP : LNEP
    {
        /// <summary>
        /// Inicializa el módulo de profesores para el rol Gestor.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para ejecutar operaciones de gestor sobre profesores.</pos>
        public LNGP(IPersistencia persistencia) : base(persistencia)
        {
        }

        /// <summary>
        /// Da de alta a un nuevo profesor en el sistema.
        /// </summary>
        /// <param name="login">Identificador único de acceso del profesor.</param>
        /// <param name="password">Contraseña de acceso del profesor.</param>
        /// <param name="nombre">Nombre completo del profesor.</param>
        /// <param name="nss">Número de la Seguridad Social único del profesor.</param>
        /// <param name="especialidad">Descripción de la especialidad del profesor.</param>
        /// <pre>Ningún parámetro puede ser nulo o vacío, y ni el login ni el NSS pueden estar registrados previamente.</pre>
        /// <pos>El profesor queda persistido en el sistema y disponible para impartir cursos.</pos>
        public void DarAltaProfesor(string login, string password, string nombre, string nss, string especialidad)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("El login del profesor es obligatorio.", nameof(login));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña del profesor es obligatoria.", nameof(password));
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del profesor es obligatorio.", nameof(nombre));
            if (string.IsNullOrWhiteSpace(nss))
                throw new ArgumentException("El NSS del profesor es obligatorio.", nameof(nss));
            if (string.IsNullOrWhiteSpace(especialidad))
                throw new ArgumentException("La especialidad del profesor es obligatoria.", nameof(especialidad));

            if (persistencia.obtenerTrabajadorPorLogin(login) != null)
                throw new InvalidOperationException("Ya existe un trabajador registrado con ese login.");

            if (persistencia.existeProfesorPorNss(nss))
                throw new InvalidOperationException("Ya existe un profesor registrado con ese NSS.");

            Profesor nuevoProfesor = new Profesor(login, password, nombre, nss, especialidad);
            persistencia.insertarTrabajador(nuevoProfesor);
        }

        /// <summary>
        /// Da de baja a un profesor existente en el sistema siempre que no deje ningún curso sin profesorado.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor a dar de baja.</param>
        /// <pre>El profesor debe existir en el sistema y todos los cursos que imparte deben contar con al menos otro profesor asignado.</pre>
        /// <pos>El profesor y sus asignaciones de impartición quedan eliminados de la persistencia.</pos>
        public void DarBajaProfesor(string loginProfesor)
        {
            if (string.IsNullOrWhiteSpace(loginProfesor))
                throw new ArgumentException("El login del profesor no puede estar vacío.", nameof(loginProfesor));

            Profesor profesor = persistencia.obtenerTrabajadorPorLogin(loginProfesor) as Profesor;
            if (profesor == null)
                throw new InvalidOperationException("No existe ningún profesor registrado con ese login.");

            List<Curso> cursosImpartidos = persistencia.obtenerCursosDeProfesor(loginProfesor);
            foreach (Curso curso in cursosImpartidos)
            {
                if (curso.Profesores.Count <= 1)
                    throw new InvalidOperationException(
                        string.Format("No se puede dar de baja al profesor porque es el único docente asignado al curso '{0}'.", curso.Codigo));
            }

            persistencia.eliminarTrabajador(loginProfesor);
        }

        /// <summary>
        /// Consulta la información detallada de un profesor concreto.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor.</param>
        /// <pre>El loginProfesor no debe ser nulo ni vacío.</pre>
        /// <pos>Devuelve el objeto Profesor correspondiente, o null si no existe.</pos>
        public Profesor ConsultarProfesor(string loginProfesor)
        {
            if (string.IsNullOrWhiteSpace(loginProfesor))
                throw new ArgumentException("El login del profesor no puede estar vacío.", nameof(loginProfesor));

            return persistencia.obtenerTrabajadorPorLogin(loginProfesor) as Profesor;
        }

        /// <summary>
        /// Obtiene el listado completo de todos los profesores dados de alta en el sistema.
        /// </summary>
        /// <pre>La persistencia debe estar inicializada.</pre>
        /// <pos>Devuelve una lista con todos los profesores registrados.</pos>
        public List<Profesor> ObtenerTodosLosProfesores()
        {
            return persistencia.obtenerTodosLosProfesores();
        }

        /// <summary>
        /// Obtiene todos los cursos que imparte un profesor específico.
        /// </summary>
        /// <param name="loginProfesor">Login identificador del profesor.</param>
        /// <pre>El loginProfesor no debe ser vacío y el profesor debe existir en el sistema.</pre>
        /// <pos>Devuelve la lista de cursos asignados al profesor.</pos>
        public List<Curso> ConsultarCursosDeProfesor(string loginProfesor)
        {
            if (string.IsNullOrWhiteSpace(loginProfesor))
                throw new ArgumentException("El login del profesor no puede estar vacío.", nameof(loginProfesor));

            Profesor profesor = persistencia.obtenerTrabajadorPorLogin(loginProfesor) as Profesor;
            if (profesor == null)
                throw new InvalidOperationException("No existe ningún profesor registrado con ese login.");

            return persistencia.obtenerCursosDeProfesor(loginProfesor);
        }

        /// <summary>
        /// Asigna un profesor dado de alta a un curso del que el gestor es responsable.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a asignar.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="gestor">Gestor autenticado que solicita la asignación.</param>
        /// <pre>El profesor y el curso deben existir, el gestor debe ser el responsable del curso y el profesor no debe estar ya asignado al curso.</pre>
        /// <pos>El profesor queda asignado al curso y la relación se persiste.</pos>
        public void AsignarProfesorACurso(string loginProfesor, string codigoCurso, Gestor gestor)
        {
            if (string.IsNullOrWhiteSpace(loginProfesor))
                throw new ArgumentException("El login del profesor no puede estar vacío.", nameof(loginProfesor));
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (gestor == null)
                throw new ArgumentNullException(nameof(gestor));

            Profesor profesor = persistencia.obtenerTrabajadorPorLogin(loginProfesor) as Profesor;
            if (profesor == null)
                throw new InvalidOperationException("El profesor debe estar dado de alta en el sistema antes de asignarlo a un curso.");

            Curso curso = persistencia.obtenerCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            if (!curso.EsGestorResponsable(gestor.Login))
                throw new InvalidOperationException("Solo el gestor responsable del curso puede asignar profesores al mismo.");

            if (curso.ImparteProfesor(loginProfesor))
                throw new InvalidOperationException("El profesor ya está asignado a este curso.");

            curso.AsignarProfesor(profesor);
            persistencia.asignarProfesorACurso(loginProfesor, codigoCurso);
        }

        /// <summary>
        /// Desasigna un profesor de un curso del que el gestor es responsable.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a desasignar.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <param name="gestor">Gestor autenticado que solicita la desasignación.</param>
        /// <pre>El curso debe existir, el gestor debe ser su responsable, el profesor debe impartirlo y el curso debe mantener al menos otro profesor.</pre>
        /// <pos>El profesor queda desvinculado del curso y el cambio se persiste.</pos>
        public void QuitarProfesorDeCurso(string loginProfesor, string codigoCurso, Gestor gestor)
        {
            if (string.IsNullOrWhiteSpace(loginProfesor))
                throw new ArgumentException("El login del profesor no puede estar vacío.", nameof(loginProfesor));
            if (string.IsNullOrWhiteSpace(codigoCurso))
                throw new ArgumentException("El código del curso no puede estar vacío.", nameof(codigoCurso));
            if (gestor == null)
                throw new ArgumentNullException(nameof(gestor));

            Curso curso = persistencia.obtenerCurso(codigoCurso);
            if (curso == null)
                throw new InvalidOperationException("No existe ningún curso con el código indicado.");

            if (!curso.EsGestorResponsable(gestor.Login))
                throw new InvalidOperationException("Solo el gestor responsable del curso puede quitar profesores del mismo.");

            if (!curso.ImparteProfesor(loginProfesor))
                throw new InvalidOperationException("El profesor indicado no imparte este curso.");

            curso.QuitarProfesor(loginProfesor);
            persistencia.desasignarProfesorDeCurso(loginProfesor, codigoCurso);
        }
    }
}

