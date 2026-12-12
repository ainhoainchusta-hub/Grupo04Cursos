using System.Collections.Generic;
using MD;

namespace Persistencia
{
    /// <summary>
    /// Define el contrato de operaciones CRUD y de gestión de relaciones para el almacenamiento persistente del sistema.
    /// </summary>
    public interface IPersistencia
    {
        /// <summary>
        /// Inserta un nuevo empleado (Gestor o Profesor) en el almacenamiento.
        /// </summary>
        /// <param name="e">Instancia de Empleado del modelo de dominio a almacenar.</param>
        /// <pre>El parámetro e no debe ser null y su Login no debe existir previamente en el sistema.</pre>
        /// <pos>El empleado queda registrado de forma persistente.</pos>
        void Create(Empleado e);

        /// <summary>
        /// Recupera un empleado a partir de su identificador único de acceso (login).
        /// </summary>
        /// <param name="login">Identificador único de acceso del empleado.</param>
        /// <pre>El parámetro login debe estar inicializado.</pre>
        /// <pos>Devuelve la instancia de Gestor o Profesor correspondiente si existe; en caso contrario, devuelve null.</pos>
        Empleado ReadEmpleado(string login);

        /// <summary>
        /// Comprueba si existe algún profesor registrado con el Número de la Seguridad Social indicado.
        /// </summary>
        /// <param name="nss">Número de la Seguridad Social a buscar.</param>
        /// <pre>El parámetro nss debe estar inicializado.</pre>
        /// <pos>Devuelve true si existe un profesor con ese NSS; false en caso contrario.</pos>
        bool ExisteProfesorPorNss(string nss);

        /// <summary>
        /// Actualiza los datos modificables de un empleado existente en el almacenamiento.
        /// </summary>
        /// <param name="e">Instancia de Empleado con los datos actualizados.</param>
        /// <pre>El parámetro e no debe ser null y debe existir previamente un registro con e.Login.</pre>
        /// <pos>Los datos del empleado quedan actualizados en la persistencia.</pos>
        void Update(Empleado e);

        /// <summary>
        /// Elimina un empleado y sus asignaciones de impartición de cursos del almacenamiento.
        /// </summary>
        /// <param name="login">Identificador único del empleado a eliminar.</param>
        /// <pre>El parámetro login debe estar inicializado.</pre>
        /// <pos>El empleado y sus relaciones directas quedan eliminados de la persistencia.</pos>
        void DeleteEmpleado(string login);

        /// <summary>
        /// Obtiene el listado completo de todos los profesores registrados en el sistema.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias de Profesor existentes.</pos>
        List<Profesor> ReadAllProfesores();

        /// <summary>
        /// Inserta un nuevo alumno en el almacenamiento.
        /// </summary>
        /// <param name="a">Instancia de Alumno del modelo de dominio a almacenar.</param>
        /// <pre>El parámetro a no debe ser null y su CodigoAlumno no debe existir previamente.</pre>
        /// <pos>El alumno queda registrado en la persistencia.</pos>
        void Create(Alumno a);

        /// <summary>
        /// Recupera un alumno a partir de su código identificador único obligatorio.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>Devuelve la instancia de Alumno correspondiente si existe; en caso contrario, devuelve null.</pos>
        Alumno ReadAlumno(string codigoAlumno);

        /// <summary>
        /// Comprueba si existe algún alumno registrado con el DNI indicado.
        /// </summary>
        /// <param name="dni">Documento Nacional de Identidad a buscar.</param>
        /// <pre>El parámetro dni debe estar inicializado.</pre>
        /// <pos>Devuelve true si existe un alumno con ese DNI; false en caso contrario.</pos>
        bool ExisteAlumnoPorDni(string dni);

        /// <summary>
        /// Actualiza los datos de un alumno existente en el almacenamiento.
        /// </summary>
        /// <param name="a">Instancia de Alumno con los datos modificados.</param>
        /// <pre>El parámetro a no debe ser null y debe existir previamente un registro con a.CodigoAlumno.</pre>
        /// <pos>Los datos del alumno quedan actualizados en la persistencia.</pos>
        void Update(Alumno a);

        /// <summary>
        /// Elimina un alumno y todas sus matrículas asociadas del almacenamiento.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a eliminar.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>El alumno y sus matrículas quedan eliminados de la persistencia.</pos>
        void DeleteAlumno(string codigoAlumno);

        /// <summary>
        /// Obtiene el listado completo de todos los alumnos registrados en el sistema.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias de Alumno almacenadas.</pos>
        List<Alumno> ReadAllAlumnos();

        /// <summary>
        /// Inserta un nuevo curso y registra las asignaciones de sus profesores iniciales.
        /// </summary>
        /// <param name="c">Instancia de Curso con su gestor responsable y profesor inicial.</param>
        /// <pre>El parámetro c no debe ser null y su Codigo no debe existir previamente.</pre>
        /// <pos>El curso y las asignaciones de sus profesores quedan guardados en la persistencia.</pos>
        void Create(Curso c);

        /// <summary>
        /// Recupera un curso completo junto con su gestor, profesores, alumnos, capítulos y materiales.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve el objeto Curso completo si existe; en caso contrario, devuelve null.</pos>
        Curso ReadCurso(string codigoCurso);

        /// <summary>
        /// Actualiza los datos generales y el estado de habilitación de un curso existente.
        /// </summary>
        /// <param name="c">Instancia de Curso con los datos actualizados.</param>
        /// <pre>El parámetro c no debe ser null y debe existir previamente un curso con c.Codigo.</pre>
        /// <pos>Los datos del curso quedan actualizados en la persistencia.</pos>
        void Update(Curso c);

        /// <summary>
        /// Elimina un curso junto con sus materiales, capítulos, profesores asignados y matrículas.
        /// </summary>
        /// <param name="codigoCurso">Código identificador único del curso a eliminar.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado.</pre>
        /// <pos>El curso y todos sus registros dependientes quedan borrados del almacenamiento.</pos>
        void DeleteCurso(string codigoCurso);

        /// <summary>
        /// Obtiene el listado completo de todos los cursos almacenados en el sistema.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve una lista con todas las instancias completas de Curso registradas.</pos>
        List<Curso> ReadAllCursos();

        /// <summary>
        /// Registra la relación Imparte entre un profesor y un curso.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El profesor y el curso deben existir previamente.</pre>
        /// <pos>La relación de impartición queda persistida.</pos>
        void AsignarProfesorACurso(string loginProfesor, string codigoCurso);

        /// <summary>
        /// Elimina la relación Imparte entre un profesor y un curso.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a desasignar.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>loginProfesor y codigoCurso deben estar inicializados.</pre>
        /// <pos>La relación de impartición queda eliminada de la persistencia.</pos>
        void DesasignarProfesorDeCurso(string loginProfesor, string codigoCurso);

        /// <summary>
        /// Obtiene todos los cursos que imparte un profesor concreto.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor.</param>
        /// <pre>El parámetro loginProfesor debe estar inicializado.</pre>
        /// <pos>Devuelve la lista de cursos asignados al profesor.</pos>
        List<Curso> ReadCursosDeProfesor(string loginProfesor);

        /// <summary>
        /// Registra la relación Matriculado entre un alumno y un curso.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El alumno y el curso deben existir previamente.</pre>
        /// <pos>La matrícula del alumno en el curso queda persistida.</pos>
        void MatricularAlumnoEnCurso(string codigoAlumno, string codigoCurso);

        /// <summary>
        /// Elimina la matrícula de un alumno en un curso concreto.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>codigoAlumno y codigoCurso deben estar inicializados.</pre>
        /// <pos>La matrícula queda eliminada de la persistencia.</pos>
        void DesmatricularAlumnoDeCurso(string codigoAlumno, string codigoCurso);

        /// <summary>
        /// Obtiene todos los cursos en los que está matriculado un alumno concreto.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno.</param>
        /// <pre>El parámetro codigoAlumno debe estar inicializado.</pre>
        /// <pos>Devuelve la lista de cursos en los que figura matriculado el alumno.</pos>
        List<Curso> ReadCursosDeAlumno(string codigoAlumno);

        /// <summary>
        /// Inserta un nuevo capítulo asociado a un curso en el almacenamiento.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="cap">Instancia de Capitulo a almacenar.</param>
        /// <pre>El curso debe existir, cap no debe ser null y el número de capítulo no debe estar repetido en ese curso.</pre>
        /// <pos>El capítulo queda almacenado y vinculado al curso.</pos>
        void CreateCapitulo(string codigoCurso, Capitulo cap);

        /// <summary>
        /// Recupera todos los capítulos de un curso ordenados por su número, con sus materiales cargados.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso.</param>
        /// <pre>El parámetro codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve la lista ordenada de objetos Capitulo del curso.</pos>
        List<Capitulo> ReadCapitulosDeCurso(string codigoCurso);

        /// <summary>
        /// Actualiza el título de un capítulo existente perteneciente a un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="cap">Instancia de Capitulo con los datos actualizados.</param>
        /// <pre>cap no debe ser null y el capítulo debe existir previamente en el curso.</pre>
        /// <pos>Los datos del capítulo quedan actualizados en la persistencia.</pos>
        void UpdateCapitulo(string codigoCurso, Capitulo cap);

        /// <summary>
        /// Elimina un capítulo y todos sus materiales asociados de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="numeroCapitulo">Número identificador del capítulo a eliminar.</param>
        /// <pre>codigoCurso debe estar inicializado.</pre>
        /// <pos>El capítulo y sus materiales quedan eliminados de la persistencia.</pos>
        void DeleteCapitulo(string codigoCurso, int numeroCapitulo);

        /// <summary>
        /// Inserta un nuevo material didáctico asociado a un capítulo de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el capítulo.</param>
        /// <param name="numeroCapitulo">Número del capítulo destino.</param>
        /// <param name="m">Instancia de Material a almacenar.</param>
        /// <pre>El capítulo debe existir, m no debe ser null y su NombreArchivo no debe existir previamente en ese capítulo.</pre>
        /// <pos>El material queda almacenado y vinculado al capítulo.</pos>
        void CreateMaterial(string codigoCurso, int numeroCapitulo, Material m);

        /// <summary>
        /// Recupera todos los materiales asociados a un capítulo concreto de un curso.
        /// </summary>
        /// <param name="codigoCurso">Código del curso.</param>
        /// <param name="numeroCapitulo">Número del capítulo.</param>
        /// <pre>codigoCurso debe estar inicializado.</pre>
        /// <pos>Devuelve la lista de objetos Material pertenecientes al capítulo.</pos>
        List<Material> ReadMaterialesDeCapitulo(string codigoCurso, int numeroCapitulo);


        /// <summary>
        /// Actualiza los atributos mutables de un material existente identificado por su clave compuesta, manteniendo inmutables su nombre de archivo y formato.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el material.</param>
        /// <param name="numeroCapitulo">Número del capítulo al que pertenece el material.</param>
        /// <param name="m">Instancia de Material con los datos modificados.</param>
        /// <pre>m no debe ser null y el material debe existir previamente en el capítulo indicado.</pre>
        /// <pos>La descripción y la disponibilidad del material quedan actualizadas en la persistencia.</pos>
        void UpdateMaterial(string codigoCurso, int numeroCapitulo, Material m);

        /// <summary>
        /// Elimina un material didáctico de un capítulo mediante su clave compuesta.
        /// </summary>
        /// <param name="codigoCurso">Código del curso al que pertenece el material.</param>
        /// <param name="numeroCapitulo">Número del capítulo al que pertenece el material.</param>
        /// <param name="nombreArchivo">Nombre del archivo del material a eliminar.</param>
        /// <pre>codigoCurso y nombreArchivo deben estar inicializados.</pre>
        /// <pos>El material queda eliminado de la persistencia.</pos>
        void DeleteMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo);
    }
}