using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MD
{
    /// <summary>
    /// Representa un curso de la plataforma, incluyendo su gestor responsable, profesores asignados, alumnos matriculados y estructura de capítulos y materiales.
    /// </summary>
    public class Curso : IEquatable<Curso>
    {
        private readonly string codigo;
        private string titulo;
        private int numeroHoras;
        private double precio;
        private bool habilitado;
        private readonly Gestor gestorResponsable;
        private readonly ColeccionProfesores profesores;
        private readonly ColeccionAlumnos alumnos;
        private readonly ColeccionCapitulos capitulos;

        /// <summary>
        /// Inicializa una nueva instancia de la clase Curso con su gestor responsable y profesor inicial obligatorio.
        /// </summary>
        /// <param name="codigo">Código identificador único del curso.</param>
        /// <param name="titulo">Título descriptivo del curso.</param>
        /// <param name="numeroHoras">Número total de horas lectivas (mayor que 0).</param>
        /// <param name="precio">Precio económico del curso (mayor o igual que 0).</param>
        /// <param name="gestor">Gestor responsable de la administración del curso.</param>
        /// <param name="profesorInicial">Profesor inicial asignado al curso.</param>
        /// <param name="habilitado">Estado inicial de habilitación del curso (por defecto false).</param>
        /// <pre>codigo y titulo no deben ser vacíos, numeroHoras > 0, precio >= 0, y gestor y profesorInicial no deben ser null.</pre>
        /// <pos>El curso queda inicializado con el estado indicado, bajo la responsabilidad de gestor y con profesorInicial asignado.</pos>
        public Curso(string codigo, string titulo, int numeroHoras, double precio, Gestor gestor, Profesor profesorInicial, bool habilitado = false)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código del curso es obligatorio.", nameof(codigo));
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título del curso es obligatorio.", nameof(titulo));
            if (numeroHoras <= 0)
                throw new ArgumentOutOfRangeException(nameof(numeroHoras), "El número de horas debe ser mayor que 0.");
            if (precio < 0)
                throw new ArgumentOutOfRangeException(nameof(precio), "El precio no puede ser negativo.");
            if (gestor == null)
                throw new ArgumentNullException(nameof(gestor));
            if (profesorInicial == null)
                throw new ArgumentNullException(nameof(profesorInicial));

            this.codigo = codigo;
            this.titulo = titulo;
            this.numeroHoras = numeroHoras;
            this.precio = precio;
            this.habilitado = habilitado;
            this.gestorResponsable = gestor;
            this.profesores = new ColeccionProfesores();
            this.alumnos = new ColeccionAlumnos();
            this.capitulos = new ColeccionCapitulos();

            this.profesores.Add(profesorInicial);
        }

        /// <summary>
        /// Obtiene el código identificador único del curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve el código del curso.</pos>
        public string Codigo { get { return this.codigo; } }

        /// <summary>
        /// Obtiene o establece el título descriptivo del curso.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza el título del curso; si es nulo o vacío lanza ArgumentException.</pos>
        public string Titulo
        {
            get { return this.titulo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El título del curso no puede estar vacío.", nameof(value));
                this.titulo = value;
            }
        }

        /// <summary>
        /// Obtiene o establece el número de horas lectivas del curso.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, debe ser mayor que 0.</pre>
        /// <pos>Devuelve o actualiza el número de horas del curso; si es menor o igual a 0 lanza ArgumentOutOfRangeException.</pos>
        public int NumeroHoras
        {
            get { return this.numeroHoras; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "El número de horas debe ser mayor que 0.");
                this.numeroHoras = value;
            }
        }

        /// <summary>
        /// Obtiene o establece el precio económico del curso.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, debe ser mayor o igual que 0.</pre>
        /// <pos>Devuelve o actualiza el precio del curso; si es negativo lanza ArgumentOutOfRangeException.</pos>
        public double Precio
        {
            get { return this.precio; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "El precio no puede ser negativo.");
                this.precio = value;
            }
        }

        /// <summary>
        /// Obtiene el estado actual de habilitación del curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve true si el curso está habilitado; false si está deshabilitado.</pos>
        public bool Habilitado { get { return this.habilitado; } }

        /// <summary>
        /// Obtiene el gestor responsable de administrar el curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve la instancia de Gestor responsable del curso.</pos>
        public Gestor GestorResponsable { get { return this.gestorResponsable; } }

        /// <summary>
        /// Obtiene una vista de solo lectura de los profesores que imparten el curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve una ReadOnlyCollection con los profesores asignados al curso.</pos>
        public ReadOnlyCollection<Profesor> Profesores { get { return new ReadOnlyCollection<Profesor>(this.profesores); } }

        /// <summary>
        /// Obtiene una vista de solo lectura de los alumnos matriculados en el curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve una ReadOnlyCollection con los alumnos matriculados en el curso.</pos>
        public ReadOnlyCollection<Alumno> Alumnos { get { return new ReadOnlyCollection<Alumno>(this.alumnos); } }

        /// <summary>
        /// Obtiene una vista de solo lectura de los capítulos del curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve una ReadOnlyCollection con los capítulos que componen el curso.</pos>
        public ReadOnlyCollection<Capitulo> Capitulos { get { return new ReadOnlyCollection<Capitulo>(this.capitulos); } }

        /// <summary>
        /// Comprueba si el login proporcionado corresponde al gestor responsable del curso.
        /// </summary>
        /// <param name="loginGestor">Login del gestor a comprobar.</param>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve true si loginGestor coincide con GestorResponsable.Login; false en caso contrario.</pos>
        public bool EsGestorResponsable(string loginGestor)
        {
            return this.gestorResponsable.Login == loginGestor;
        }

        /// <summary>
        /// Habilita el curso para su funcionamiento normal.
        /// </summary>
        /// <param name="gestor">Gestor que solicita la habilitación.</param>
        /// <pre>gestor no debe ser null, debe ser el gestor responsable del curso y el curso debe estar deshabilitado.</pre>
        /// <pos>La propiedad Habilitado pasa a true; si el gestor no es responsable o ya estaba habilitado, lanza InvalidOperationException.</pos>
        public void Habilitar(Gestor gestor)
        {
            if (gestor == null || !EsGestorResponsable(gestor.Login))
                throw new InvalidOperationException("Solo el gestor responsable del curso puede habilitarlo.");
            if (this.habilitado)
                throw new InvalidOperationException("El curso ya se encuentra habilitado.");

            this.habilitado = true;
        }

        /// <summary>
        /// Deshabilita temporalmente el curso.
        /// </summary>
        /// <param name="gestor">Gestor que solicita la deshabilitación.</param>
        /// <pre>gestor no debe ser null, debe ser el gestor responsable del curso y el curso debe estar habilitado.</pre>
        /// <pos>La propiedad Habilitado pasa a false; si el gestor no es responsable o ya estaba deshabilitado, lanza InvalidOperationException.</pos>
        public void Deshabilitar(Gestor gestor)
        {
            if (gestor == null || !EsGestorResponsable(gestor.Login))
                throw new InvalidOperationException("Solo el gestor responsable del curso puede deshabilitarlo.");
            if (!this.habilitado)
                throw new InvalidOperationException("El curso ya se encuentra deshabilitado.");

            this.habilitado = false;
        }

        /// <summary>
        /// Asigna un profesor adicional como docente del curso.
        /// </summary>
        /// <param name="profesor">Instancia de Profesor a asignar.</param>
        /// <pre>profesor no debe ser null y no debe estar ya asignado al curso.</pre>
        /// <pos>El profesor queda añadido a la colección de profesores del curso.</pos>
        public void AsignarProfesor(Profesor profesor)
        {
            if (profesor == null)
                throw new ArgumentNullException(nameof(profesor));
            if (this.profesores.Contains(profesor.Login))
                throw new InvalidOperationException("El profesor ya está asignado a este curso.");

            this.profesores.Add(profesor);
        }

        /// <summary>
        /// Desasigna un profesor del curso manteniendo siempre al menos un docente asignado.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a desasignar.</param>
        /// <pre>El profesor debe impartir el curso y deben quedar al menos dos profesores antes de retirarlo.</pre>
        /// <pos>El profesor queda eliminado de la colección de profesores del curso.</pos>
        public void QuitarProfesor(string loginProfesor)
        {
            if (!this.profesores.Contains(loginProfesor))
                throw new InvalidOperationException("El profesor no imparte este curso.");
            if (this.profesores.Count <= 1)
                throw new InvalidOperationException("Un curso debe tener al menos un profesor asignado.");

            this.profesores.Remove(loginProfesor);
        }

        /// <summary>
        /// Comprueba si un profesor concreto imparte este curso.
        /// </summary>
        /// <param name="loginProfesor">Login del profesor a verificar.</param>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve true si el profesor está asignado al curso; false en caso contrario.</pos>
        public bool ImparteProfesor(string loginProfesor)
        {
            if (string.IsNullOrWhiteSpace(loginProfesor))
                return false;

            return this.profesores.Contains(loginProfesor);
        }

        /// <summary>
        /// Matricula a un alumno en el curso.
        /// </summary>
        /// <param name="alumno">Instancia de Alumno a matricular.</param>
        /// <pre>alumno no debe ser null y no debe estar ya matriculado en este curso.</pre>
        /// <pos>El alumno queda añadido a la colección de alumnos matriculados.</pos>
        public void MatricularAlumno(Alumno alumno)
        {
            if (alumno == null)
                throw new ArgumentNullException(nameof(alumno));
            if (this.alumnos.Contains(alumno.CodigoAlumno))
                throw new InvalidOperationException("El alumno ya está matriculado en este curso.");

            this.alumnos.Add(alumno);
        }

        /// <summary>
        /// Cancela la matrícula de un alumno en el curso.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a desmatricular.</param>
        /// <pre>El alumno debe estar matriculado previamente en el curso.</pre>
        /// <pos>El alumno queda eliminado de la colección de alumnos del curso.</pos>
        public void DesmatricularAlumno(string codigoAlumno)
        {
            if (!this.alumnos.Contains(codigoAlumno))
                throw new InvalidOperationException("El alumno no está matriculado en este curso.");

            this.alumnos.Remove(codigoAlumno);
        }

        /// <summary>
        /// Comprueba si un alumno está matriculado en el curso.
        /// </summary>
        /// <param name="codigoAlumno">Código único del alumno a verificar.</param>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve true si el alumno figura en la colección de matriculados; false en caso contrario.</pos>
        public bool EstaMatriculado(string codigoAlumno)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                return false;

            return this.alumnos.Contains(codigoAlumno);
        }

        /// <summary>
        /// Añade un nuevo capítulo a la estructura del curso.
        /// </summary>
        /// <param name="capitulo">Instancia de Capitulo a añadir.</param>
        /// <pre>capitulo no debe ser null y su número no debe existir previamente en el curso.</pre>
        /// <pos>El capítulo queda añadido a la colección de capítulos del curso.</pos>
        public void AgregarCapitulo(Capitulo capitulo)
        {
            if (capitulo == null)
                throw new ArgumentNullException(nameof(capitulo));
            if (this.capitulos.Contains(capitulo.Numero))
                throw new InvalidOperationException("Ya existe un capítulo con ese número en este curso.");

            this.capitulos.Add(capitulo);
        }

        /// <summary>
        /// Modifica el título de un capítulo existente del curso.
        /// </summary>
        /// <param name="numero">Número identificador del capítulo a modificar.</param>
        /// <param name="nuevoTitulo">Nuevo título descriptivo del capítulo.</param>
        /// <pre>El capítulo debe existir en el curso y nuevoTitulo no debe estar vacío.</pre>
        /// <pos>El título del capítulo queda actualizado.</pos>
        public void ModificarCapitulo(int numero, string nuevoTitulo)
        {
            Capitulo cap = ObtenerCapitulo(numero);
            if (cap == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            cap.Titulo = nuevoTitulo;
        }

        /// <summary>
        /// Elimina un capítulo y todos sus materiales asociados del curso.
        /// </summary>
        /// <param name="numero">Número identificador del capítulo a eliminar.</param>
        /// <pre>El capítulo indicado debe existir en el curso.</pre>
        /// <pos>El capítulo queda eliminado de la colección de capítulos del curso.</pos>
        public void EliminarCapitulo(int numero)
        {
            if (!this.capitulos.Contains(numero))
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            this.capitulos.Remove(numero);
        }

        /// <summary>
        /// Busca y devuelve un capítulo del curso por su número.
        /// </summary>
        /// <param name="numero">Número del capítulo a buscar.</param>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve el objeto Capitulo si existe en el curso; en caso contrario, devuelve null.</pos>
        public Capitulo ObtenerCapitulo(int numero)
        {
            if (!this.capitulos.Contains(numero))
                return null;

            return this.capitulos[numero];
        }

        /// <summary>
        /// Comprueba si existe un capítulo con el número indicado dentro del curso.
        /// </summary>
        /// <param name="numero">Número de capítulo a comprobar.</param>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve true si el capítulo existe en el curso; false en caso contrario.</pos>
        public bool ExisteCapitulo(int numero)
        {
            return this.capitulos.Contains(numero);
        }

        /// <summary>
        /// Obtiene todos los capítulos del curso ordenados ascendentemente por su número.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve una lista ordenada de objetos Capitulo.</pos>
        public List<Capitulo> ObtenerCapitulosOrdenados()
        {
            List<Capitulo> lista = new List<Capitulo>(this.capitulos);
            lista.Sort();
            return lista;
        }

        /// <summary>
        /// Añade un material didáctico a un capítulo concreto del curso.
        /// </summary>
        /// <param name="numCapitulo">Número del capítulo destino.</param>
        /// <param name="material">Instancia de Material a añadir.</param>
        /// <pre>El capítulo debe existir, material no debe ser null y su NombreArchivo no debe existir en ese capítulo.</pre>
        /// <pos>El material queda añadido al capítulo especificado.</pos>
        public void AnadirMaterialACapitulo(int numCapitulo, Material material)
        {
            Capitulo cap = ObtenerCapitulo(numCapitulo);
            if (cap == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            cap.AgregarMaterial(material);
        }

        /// <summary>
        /// Modifica la descripción y disponibilidad de un material perteneciente a un capítulo del curso.
        /// </summary>
        /// <param name="numCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre de archivo del material a modificar.</param>
        /// <param name="descripcion">Nueva descripción del material.</param>
        /// <param name="disponible">Nuevo estado de disponibilidad para los alumnos.</param>
        /// <pre>Tanto el capítulo como el material deben existir y descripcion no debe ser vacía.</pre>
        /// <pos>El material queda actualizado dentro del capítulo.</pos>
        public void ModificarMaterialDeCapitulo(int numCapitulo, string nombreArchivo, string descripcion, bool disponible)
        {
            Capitulo cap = ObtenerCapitulo(numCapitulo);
            if (cap == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            cap.ModificarMaterial(nombreArchivo, descripcion, disponible);
        }

        /// <summary>
        /// Elimina un material de un capítulo concreto del curso.
        /// </summary>
        /// <param name="numCapitulo">Número del capítulo que contiene el material.</param>
        /// <param name="nombreArchivo">Nombre de archivo del material a eliminar.</param>
        /// <pre>Tanto el capítulo como el material deben existir en el curso.</pre>
        /// <pos>El material queda eliminado del capítulo indicado.</pos>
        public void EliminarMaterialDeCapitulo(int numCapitulo, string nombreArchivo)
        {
            Capitulo cap = ObtenerCapitulo(numCapitulo);
            if (cap == null)
                throw new InvalidOperationException("No existe ningún capítulo con ese número en el curso.");

            cap.EliminarMaterial(nombreArchivo);
        }

        /// <summary>
        /// Obtiene todos los materiales (disponibles y no disponibles) de todos los capítulos del curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve una lista con todos los materiales del curso ordenados por capítulo.</pos>
        public List<Material> ObtenerTodosLosMateriales()
        {
            List<Material> todos = new List<Material>();
            foreach (Capitulo cap in ObtenerCapitulosOrdenados())
                todos.AddRange(cap.Materiales);

            return todos;
        }

        /// <summary>
        /// Obtiene todos los materiales marcados como disponibles para los alumnos a lo largo de todos los capítulos del curso.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve una lista con los objetos Material cuya propiedad Disponible es true.</pos>
        public List<Material> ObtenerMaterialesDisponibles()
        {
            List<Material> disponibles = new List<Material>();
            foreach (Capitulo cap in ObtenerCapitulosOrdenados())
                disponibles.AddRange(cap.ObtenerMaterialesDisponibles());

            return disponibles;
        }

        /// <summary>
        /// Calcula la rentabilidad económica del curso multiplicando su precio por el número de alumnos matriculados.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve un valor double mayor o igual que 0 correspondiente a los ingresos totales del curso.</pos>
        public double CalcularRentabilidad()
        {
            return this.precio * this.alumnos.Count;
        }

        /// <summary>
        /// Determina si otro curso es igual al actual comparando su clave natural (Codigo).
        /// </summary>
        /// <param name="other">Otro objeto Curso con el que comparar.</param>
        /// <pre>Ninguna; other puede ser null.</pre>
        /// <pos>Devuelve true si other no es null y ambos cursos tienen el mismo Codigo; false en caso contrario.</pos>
        public bool Equals(Curso other)
        {
            if (other == null) return false;
            return this.codigo == other.codigo;
        }

        /// <summary>
        /// Determina si el objeto especificado es un Curso igual al actual.
        /// </summary>
        /// <param name="obj">Objeto a comparar con la instancia actual.</param>
        /// <pre>Ninguna; obj puede ser null.</pre>
        /// <pos>Devuelve true si obj es una instancia de Curso con el mismo Codigo; false en caso contrario.</pos>
        public override bool Equals(object obj)
        {
            return Equals(obj as Curso);
        }

        /// <summary>
        /// Devuelve el código hash del curso basado en su Codigo.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve el valor entero hash correspondiente al código del curso.</pos>
        public override int GetHashCode()
        {
            return this.codigo.GetHashCode();
        }

        /// <summary>
        /// Devuelve una representación en cadena de texto del curso con su código, título y estado.
        /// </summary>
        /// <pre>La instancia de Curso debe estar inicializada.</pre>
        /// <pos>Devuelve una cadena con el formato "Codigo - Titulo (Habilitado/Deshabilitado)".</pos>
        public override string ToString()
        {
            return string.Format("{0} - {1} ({2})", this.codigo, this.titulo, this.habilitado ? "Habilitado" : "Deshabilitado");
        }
    }
}