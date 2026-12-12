using System;

namespace MD
{
    /// <summary>
    /// Representa a un alumno registrado en el sistema que puede matricularse en uno o varios cursos.
    /// </summary>
    public class Alumno : IEquatable<Alumno>
    {
        private readonly string codigoAlumno;
        private string nombre;
        private readonly string dni;

        /// <summary>
        /// Inicializa una nueva instancia de la clase Alumno.
        /// </summary>
        /// <param name="codigoAlumno">Código identificador único y obligatorio del alumno.</param>
        /// <param name="nombre">Nombre completo del alumno.</param>
        /// <param name="dni">Documento Nacional de Identidad del alumno.</param>
        /// <pre>Los parámetros codigoAlumno, nombre y dni no deben ser nulos, vacíos ni contener solo espacios.</pre>
        /// <pos>La instancia de Alumno queda creada con su código único y DNI inmutables, y su nombre inicializado.</pos>
        public Alumno(string codigoAlumno, string nombre, string dni)
        {
            if (string.IsNullOrWhiteSpace(codigoAlumno))
                throw new ArgumentException("El código del alumno es obligatorio.", nameof(codigoAlumno));
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del alumno es obligatorio.", nameof(nombre));
            if (string.IsNullOrWhiteSpace(dni))
                throw new ArgumentException("El DNI del alumno es obligatorio.", nameof(dni));

            this.codigoAlumno = codigoAlumno;
            this.nombre = nombre;
            this.dni = dni;
        }

        /// <summary>
        /// Obtiene el código identificador único del alumno.
        /// </summary>
        /// <pre>La instancia de Alumno debe estar inicializada.</pre>
        /// <pos>Devuelve el código único del alumno.</pos>
        public string CodigoAlumno { get { return this.codigoAlumno; } }

        /// <summary>
        /// Obtiene o establece el nombre completo del alumno.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza el nombre del alumno; si es nulo o vacío lanza ArgumentException.</pos>
        public string Nombre
        {
            get { return this.nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre del alumno no puede estar vacío.", nameof(value));
                this.nombre = value;
            }
        }

        /// <summary>
        /// Obtiene el Documento Nacional de Identidad del alumno.
        /// </summary>
        /// <pre>La instancia de Alumno debe estar inicializada.</pre>
        /// <pos>Devuelve el DNI del alumno.</pos>
        public string Dni { get { return this.dni; } }

        /// <summary>
        /// Determina si otro alumno es igual al actual comparando su clave primaria (CodigoAlumno).
        /// </summary>
        /// <param name="other">Otro objeto Alumno con el que comparar.</param>
        /// <pre>Ninguna; other puede ser null.</pre>
        /// <pos>Devuelve true si other no es null y ambos alumnos tienen el mismo CodigoAlumno; false en caso contrario.</pos>
        public bool Equals(Alumno other)
        {
            if (other == null) return false;
            return this.codigoAlumno == other.codigoAlumno;
        }

        /// <summary>
        /// Determina si el objeto especificado es un Alumno igual al actual.
        /// </summary>
        /// <param name="obj">Objeto a comparar con la instancia actual.</param>
        /// <pre>Ninguna; obj puede ser null.</pre>
        /// <pos>Devuelve true si obj es una instancia de Alumno con el mismo CodigoAlumno; false en caso contrario.</pos>
        public override bool Equals(object obj)
        {
            return Equals(obj as Alumno);
        }

        /// <summary>
        /// Devuelve el código hash del alumno basado en su CodigoAlumno.
        /// </summary>
        /// <pre>La instancia de Alumno debe estar inicializada.</pre>
        /// <pos>Devuelve el valor entero hash correspondiente al CodigoAlumno.</pos>
        public override int GetHashCode()
        {
            return this.codigoAlumno.GetHashCode();
        }

        /// <summary>
        /// Devuelve una representación en cadena de texto del alumno.
        /// </summary>
        /// <pre>La instancia de Alumno debe estar inicializada.</pre>
        /// <pos>Devuelve una cadena con el formato "CodigoAlumno - Nombre (Dni)".</pos>
        public override string ToString()
        {
            return string.Format("{0} - {1} ({2})", this.codigoAlumno, this.nombre, this.dni);
        }
    }
}