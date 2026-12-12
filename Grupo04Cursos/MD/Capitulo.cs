using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MD
{
    /// <summary>
    /// Representa un capítulo dentro de la estructura de un curso y gestiona la colección de materiales asociados a él.
    /// </summary>
    public class Capitulo : IEquatable<Capitulo>, IComparable<Capitulo>
    {
        private readonly int numero;
        private string titulo;
        private readonly ColeccionMateriales materiales;

        /// <summary>
        /// Inicializa una nueva instancia de la clase Capitulo.
        /// </summary>
        /// <param name="numero">Número secuencial del capítulo dentro del curso (mayor que 0).</param>
        /// <param name="titulo">Título descriptivo del capítulo.</param>
        /// <pre>numero debe ser mayor que 0 y titulo no debe ser nulo ni vacío.</pre>
        /// <pos>El capítulo queda creado con su número inmutable, su título y una colección vacía de materiales.</pos>
        public Capitulo(int numero, string titulo)
        {
            if (numero <= 0)
                throw new ArgumentOutOfRangeException(nameof(numero), "El número de capítulo debe ser mayor que 0.");
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título del capítulo no puede estar vacío.", nameof(titulo));

            this.numero = numero;
            this.titulo = titulo;
            this.materiales = new ColeccionMateriales();
        }

        /// <summary>
        /// Obtiene el número identificador del capítulo dentro del curso.
        /// </summary>
        /// <pre>La instancia de Capitulo debe estar inicializada.</pre>
        /// <pos>Devuelve el número entero del capítulo.</pos>
        public int Numero { get { return this.numero; } }

        /// <summary>
        /// Obtiene o establece el título descriptivo del capítulo.
        /// </summary>
        /// <pre>Al asignar un nuevo valor, este debe estar inicializado y no ser vacío.</pre>
        /// <pos>Devuelve o actualiza el título del capítulo; si es nulo o vacío lanza ArgumentException.</pos>
        public string Titulo
        {
            get { return this.titulo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El título del capítulo no puede estar vacío.", nameof(value));
                this.titulo = value;
            }
        }

        /// <summary>
        /// Obtiene una vista de solo lectura de todos los materiales pertenecientes al capítulo.
        /// </summary>
        /// <pre>La instancia de Capitulo debe estar inicializada.</pre>
        /// <pos>Devuelve una ReadOnlyCollection con los materiales actuales del capítulo.</pos>
        public ReadOnlyCollection<Material> Materiales { get { return new ReadOnlyCollection<Material>(this.materiales); } }

        /// <summary>
        /// Añade un nuevo material didáctico al capítulo.
        /// </summary>
        /// <param name="material">Instancia de Material a añadir.</param>
        /// <pre>material no debe ser null y no debe existir otro material con el mismo NombreArchivo en este capítulo.</pre>
        /// <pos>El material queda incorporado a la colección interna de materiales del capítulo.</pos>
        public void AgregarMaterial(Material material)
        {
            if (material == null)
                throw new ArgumentNullException(nameof(material));
            if (this.materiales.Contains(material.NombreArchivo))
                throw new InvalidOperationException("Ya existe un material con ese nombre de archivo en este capítulo.");

            this.materiales.Add(material);
        }

        /// <summary>
        /// Modifica la descripción y la disponibilidad de un material existente en el capítulo.
        /// </summary>
        /// <param name="nombreArchivo">Nombre de archivo que identifica al material.</param>
        /// <param name="descripcion">Nueva descripción del material.</param>
        /// <param name="disponible">Nuevo estado de disponibilidad para los alumnos.</param>
        /// <pre>El material debe existir en el capítulo y descripcion no debe ser vacía.</pre>
        /// <pos>Los atributos del material quedan actualizados.</pos>
        public void ModificarMaterial(string nombreArchivo, string descripcion, bool disponible)
        {
            Material mat = ObtenerMaterial(nombreArchivo);
            if (mat == null)
                throw new InvalidOperationException("No existe ningún material con ese nombre de archivo en este capítulo.");

            mat.ActualizarDescripcion(descripcion);
            mat.CambiarDisponibilidad(disponible);
        }

        /// <summary>
        /// Cambia únicamente el estado de disponibilidad de un material del capítulo.
        /// </summary>
        /// <param name="nombreArchivo">Nombre de archivo que identifica al material.</param>
        /// <param name="disponible">Nuevo valor booleano de disponibilidad.</param>
        /// <pre>El material indicado debe existir en el capítulo.</pre>
        /// <pos>La disponibilidad del material queda actualizada.</pos>
        public void CambiarDisponibilidadMaterial(string nombreArchivo, bool disponible)
        {
            Material mat = ObtenerMaterial(nombreArchivo);
            if (mat == null)
                throw new InvalidOperationException("No existe ningún material con ese nombre de archivo en este capítulo.");

            mat.CambiarDisponibilidad(disponible);
        }

        /// <summary>
        /// Elimina un material del capítulo a partir de su nombre de archivo.
        /// </summary>
        /// <param name="nombreArchivo">Nombre de archivo del material a eliminar.</param>
        /// <pre>El material con ese nombre de archivo debe existir en el capítulo.</pre>
        /// <pos>El material queda eliminado de la colección de materiales del capítulo.</pos>
        public void EliminarMaterial(string nombreArchivo)
        {
            if (!this.materiales.Contains(nombreArchivo))
                throw new InvalidOperationException("No existe ningún material con ese nombre de archivo en este capítulo.");

            this.materiales.Remove(nombreArchivo);
        }

        /// <summary>
        /// Busca y devuelve un material del capítulo por su nombre de archivo.
        /// </summary>
        /// <param name="nombreArchivo">Nombre de archivo a buscar.</param>
        /// <pre>Ninguna; nombreArchivo puede ser nulo o vacío.</pre>
        /// <pos>Devuelve el objeto Material si existe en el capítulo; de lo contrario, devuelve null.</pos>
        public Material ObtenerMaterial(string nombreArchivo)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo) || !this.materiales.Contains(nombreArchivo))
                return null;

            return this.materiales[nombreArchivo];
        }

        /// <summary>
        /// Comprueba si existe un material con el nombre de archivo especificado dentro del capítulo.
        /// </summary>
        /// <param name="nombreArchivo">Nombre de archivo a comprobar.</param>
        /// <pre>Ninguna.</pre>
        /// <pos>Devuelve true si el material existe en el capítulo; false en caso contrario.</pos>
        public bool ExisteMaterial(string nombreArchivo)
        {
            if (string.IsNullOrWhiteSpace(nombreArchivo))
                return false;

            return this.materiales.Contains(nombreArchivo);
        }

        /// <summary>
        /// Obtiene la lista de materiales del capítulo marcados como disponibles para los alumnos.
        /// </summary>
        /// <pre>La instancia de Capitulo debe estar inicializada.</pre>
        /// <pos>Devuelve una lista con los objetos Material cuya propiedad Disponible es true.</pos>
        public List<Material> ObtenerMaterialesDisponibles()
        {
            List<Material> disponibles = new List<Material>();
            foreach (Material m in this.materiales)
            {
                if (m.Disponible)
                    disponibles.Add(m);
            }
            return disponibles;
        }

        /// <summary>
        /// Compara el capítulo actual con otro capítulo según su número secuencial para permitir la ordenación.
        /// </summary>
        /// <param name="other">Otro capítulo con el que comparar.</param>
        /// <pre>Ninguna; other puede ser null.</pre>
        /// <pos>Devuelve un entero negativo, cero o positivo según si este capítulo precede, equivale o sigue a other.</pos>
        public int CompareTo(Capitulo other)
        {
            if (other == null) return 1;
            return this.numero.CompareTo(other.numero);
        }

        /// <summary>
        /// Determina si otro capítulo es igual al actual comparando su número.
        /// </summary>
        /// <param name="other">Otro objeto Capitulo con el que comparar.</param>
        /// <pre>Ninguna; other puede ser null.</pre>
        /// <pos>Devuelve true si other no es null y ambos capítulos tienen el mismo Numero; false en caso contrario.</pos>
        public bool Equals(Capitulo other)
        {
            if (other == null) return false;
            return this.numero == other.numero;
        }

        /// <summary>
        /// Determina si el objeto especificado es un Capitulo igual al actual.
        /// </summary>
        /// <param name="obj">Objeto a comparar con la instancia actual.</param>
        /// <pre>Ninguna; obj puede ser null.</pre>
        /// <pos>Devuelve true si obj es una instancia de Capitulo con el mismo Numero; false en caso contrario.</pos>
        public override bool Equals(object obj)
        {
            return Equals(obj as Capitulo);
        }

        /// <summary>
        /// Devuelve el código hash del capítulo basado en su Numero.
        /// </summary>
        /// <pre>La instancia de Capitulo debe estar inicializada.</pre>
        /// <pos>Devuelve el valor entero hash correspondiente al número del capítulo.</pos>
        public override int GetHashCode()
        {
            return this.numero.GetHashCode();
        }

        /// <summary>
        /// Devuelve una representación en cadena de texto del capítulo.
        /// </summary>
        /// <pre>La instancia de Capitulo debe estar inicializada.</pre>
        /// <pos>Devuelve una cadena con el formato "Capítulo Numero: Titulo".</pos>
        public override string ToString()
        {
            return string.Format("Capítulo {0}: {1}", this.numero, this.titulo);
        }
    }
}