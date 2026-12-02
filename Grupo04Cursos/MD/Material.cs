using System;

namespace MD
{
    /// <summary>
    /// Representa un material didáctico asociado a un capítulo de un curso.
    /// </summary>
    public class Material : IEquatable<Material>
    {
        private string descripcion;
        private bool disponible;
        private string nombreArchivo;
        private FormatoArchivo formato;

        /// <summary>
        /// Inicializa una nueva instancia vacía de la clase Material con valores por defecto.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>El material queda inicializado con cadenas vacías, no disponible y formato pdf por defecto.</pos>
        public Material()
        {
            this.descripcion = "";
            this.disponible = false;
            this.nombreArchivo = "";
            this.formato = FormatoArchivo.pdf;
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase Material con todos sus datos.
        /// </summary>
        /// <param name="descripcion">Descripción del contenido del material.</param>
        /// <param name="disponible">Indica si el material es visible para los alumnos del curso.</param>
        /// <param name="nombreArchivo">Nombre identificador del archivo del material.</param>
        /// <param name="formato">Formato de archivo perteneciente a la enumeración FormatoArchivo.</param>
        /// <pre>descripcion y nombreArchivo no deben ser nulos, vacíos ni contener solo espacios.</pre>
        /// <pos>La instancia de Material queda creada con todos sus atributos validados.</pos>
        public Material(string descripcion, bool disponible, string nombreArchivo, FormatoArchivo formato)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción no puede estar vacía.", nameof(descripcion));
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                throw new ArgumentException("El nombre de archivo no puede estar vacío.", nameof(nombreArchivo));

            this.descripcion = descripcion;
            this.disponible = disponible;
            this.nombreArchivo = nombreArchivo;
            this.formato = formato;
        }

        /// <summary>
        /// Obtiene o establece la descripción del material didáctico.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado.</pre>
        /// <pos>Devuelve o actualiza la descripción del material.</pos>
        public string Descripcion { get { return this.descripcion; } set { this.descripcion = value; } }

        /// <summary>
        /// Obtiene o establece si el material está disponible para los alumnos del curso.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve o actualiza el estado de disponibilidad del material.</pos>
        public bool Disponible { get { return this.disponible; } set { this.disponible = value; } }

        /// <summary>
        /// Obtiene el nombre del archivo que identifica al material dentro de su capítulo.
        /// </summary>
        /// <pre>La instancia de Material debe estar inicializada.</pre>
        /// <pos>Devuelve el nombre del archivo del material.</pos>
        public string NombreArchivo { get { return this.nombreArchivo; } }

        /// <summary>
        /// Obtiene el formato de archivo del material.
        /// </summary>
        /// <pre>La instancia de Material debe estar inicializada.</pre>
        /// <pos>Devuelve el valor de FormatoArchivo correspondiente.</pos>
        public FormatoArchivo Formato { get { return this.formato; } }

        /// <summary>
        /// Cambia el estado de disponibilidad del material para los alumnos.
        /// </summary>
        /// <param name="disponible">True para hacerlo visible a los alumnos; false para ocultarlo.</param>
        /// <pre>Ninguna.</pre>
        /// <pos>La propiedad Disponible queda actualizada al valor indicado.</pos>
        public void CambiarDisponibilidad(bool disponible)
        {
            this.disponible = disponible;
        }

        /// <summary>
        /// Actualiza la descripción del material validando que no quede vacía.
        /// </summary>
        /// <param name="nuevaDescripcion">Nueva descripción del material.</param>
        /// <pre>nuevaDescripcion no debe ser nula ni vacía.</pre>
        /// <pos>La descripción del material queda actualizada; si es inválida lanza ArgumentException.</pos>
        public void ActualizarDescripcion(string nuevaDescripcion)
        {
            if (string.IsNullOrWhiteSpace(nuevaDescripcion))
                throw new ArgumentException("La descripción no puede estar vacía.", nameof(nuevaDescripcion));

            this.descripcion = nuevaDescripcion;
        }

        /// <summary>
        /// Actualiza el nombre de archivo y el formato del material.
        /// </summary>
        /// <param name="nuevoNombreArchivo">Nuevo nombre de archivo del material.</param>
        /// <param name="nuevoFormato">Nuevo formato de archivo permitido.</param>
        /// <pre>nuevoNombreArchivo no debe ser nulo ni vacío.</pre>
        /// <pos>El nombre de archivo y el formato quedan actualizados; si el nombre es inválido lanza ArgumentException.</pos>
        public void ActualizarArchivo(string nuevoNombreArchivo, FormatoArchivo nuevoFormato)
        {
            if (string.IsNullOrWhiteSpace(nuevoNombreArchivo))
                throw new ArgumentException("El nombre de archivo no puede estar vacío.", nameof(nuevoNombreArchivo));

            this.nombreArchivo = nuevoNombreArchivo;
            this.formato = nuevoFormato;
        }

        /// <summary>
        /// Determina si otro material es igual al actual comparando su NombreArchivo.
        /// </summary>
        /// <param name="other">Otro objeto Material con el que comparar.</param>
        /// <pre>Ninguna; other puede ser null.</pre>
        /// <pos>Devuelve true si other no es null y ambos materiales tienen el mismo NombreArchivo; false en caso contrario.</pos>
        public bool Equals(Material other)
        {
            if (other == null) return false;
            return this.nombreArchivo == other.nombreArchivo;
        }

        /// <summary>
        /// Determina si el objeto especificado es un Material igual al actual.
        /// </summary>
        /// <param name="obj">Objeto a comparar con la instancia actual.</param>
        /// <pre>Ninguna; obj puede ser null.</pre>
        /// <pos>Devuelve true si obj es una instancia de Material con el mismo NombreArchivo; false en caso contrario.</pos>
        public override bool Equals(object obj)
        {
            return Equals(obj as Material);
        }

        /// <summary>
        /// Devuelve el código hash del material basado en su NombreArchivo.
        /// </summary>
        /// <pre>La instancia de Material debe estar inicializada.</pre>
        /// <pos>Devuelve el valor entero hash correspondiente al NombreArchivo.</pos>
        public override int GetHashCode()
        {
            return this.nombreArchivo.GetHashCode();
        }

        /// <summary>
        /// Devuelve una representación en cadena de texto del material.
        /// </summary>
        /// <pre>La instancia de Material debe estar inicializada.</pre>
        /// <pos>Devuelve una cadena con el formato "NombreArchivo [formato] (Disponible/No disponible)".</pos>
        public override string ToString()
        {
            return string.Format("{0} [{1}] ({2})", this.nombreArchivo, this.formato, this.disponible ? "Disponible" : "No disponible");
        }
    }
}