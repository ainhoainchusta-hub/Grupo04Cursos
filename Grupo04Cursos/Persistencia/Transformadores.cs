using System;
using MD;

namespace Persistencia
{
    /// <summary>
    /// Se encarga de transformar los objetos del Modelo de Dominio (MD) a sus entidades de persistencia (*Dato) y viceversa.
    /// </summary>
    internal class Transformadores
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase Transformadores.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <pos>La instancia de Transformadores queda lista para realizar conversiones entre MD y Persistencia.</pos>
        internal Transformadores()
        {
        }

        /// <summary>
        /// Convierte un objeto Alumno del Modelo de Dominio en su representación AlumnoDato para persistencia.
        /// </summary>
        /// <param name="a">Instancia de Alumno a transformar.</param>
        /// <pre>El parámetro a puede ser null o una instancia válida de Alumno.</pre>
        /// <pos>Devuelve una nueva instancia de AlumnoDato con los mismos datos si a no es null; en caso contrario, devuelve null.</pos>
        internal AlumnoDato AAlumnoDato(Alumno a)
        {
            if (a == null)
                return null;

            return new AlumnoDato(a.CodigoAlumno, a.Nombre, a.Dni);
        }

        /// <summary>
        /// Convierte un objeto AlumnoDato de persistencia en su representación Alumno del Modelo de Dominio.
        /// </summary>
        /// <param name="ad">Instancia de AlumnoDato a transformar.</param>
        /// <pre>El parámetro ad puede ser null o una instancia válida de AlumnoDato.</pre>
        /// <pos>Devuelve una nueva instancia de Alumno con los datos recuperados si ad no es null; en caso contrario, devuelve null.</pos>
        internal Alumno AAlumno(AlumnoDato ad)
        {
            if (ad == null)
                return null;

            return new Alumno(ad.Id, ad.Nombre, ad.Dni);
        }

        /// <summary>
        /// Convierte un objeto Trabajador (Gestor o Profesor) del Modelo de Dominio en su entidad TrabajadorDato correspondiente.
        /// </summary>
        /// <param name="t">Instancia de Trabajador (Gestor o Profesor) a transformar.</param>
        /// <pre>El parámetro t debe ser null, o bien una instancia concreta de Gestor o Profesor.</pre>
        /// <pos>Devuelve ProfesorDato o GestorDato según el tipo de t, o null si t es null; lanza InvalidOperationException si el subtipo no está soportado.</pos>
        internal TrabajadorDato ATrabajadorDato(Trabajador t)
        {
            if (t == null)
                return null;

            if (t is Profesor)
            {
                Profesor p = (Profesor)t;
                return new ProfesorDato(p.Login, p.Contrasena, p.Nombre, p.Nss, p.Especialidad);
            }
            if (t is Gestor)
            {
                Gestor g = (Gestor)t;
                return new GestorDato(g.Login, g.Contrasena, g.Nombre);
            }

            throw new InvalidOperationException("Tipo de trabajador no soportado.");
        }

        /// <summary>
        /// Convierte una entidad TrabajadorDato (GestorDato o ProfesorDato) en su objeto Trabajador del Modelo de Dominio.
        /// </summary>
        /// <param name="td">Instancia de TrabajadorDato a transformar.</param>
        /// <pre>El parámetro td debe ser null, o bien una instancia concreta de GestorDato o ProfesorDato.</pre>
        /// <pos>Devuelve Profesor o Gestor según el tipo de td, o null si td es null; lanza InvalidOperationException si el subtipo no está soportado.</pos>
        internal Trabajador ATrabajador(TrabajadorDato td)
        {
            if (td == null)
                return null;

            if (td is ProfesorDato)
            {
                ProfesorDato pd = (ProfesorDato)td;
                return new Profesor(pd.Id, pd.Psw, pd.Nombre, pd.Nss, pd.Especialidad);
            }
            if (td is GestorDato)
            {
                GestorDato gd = (GestorDato)td;
                return new Gestor(gd.Id, gd.Psw, gd.Nombre);
            }

            throw new InvalidOperationException("Tipo de trabajador dato no soportado.");
        }

        /// <summary>
        /// Convierte un objeto Curso del Modelo de Dominio en su entidad CursoDato para persistencia.
        /// </summary>
        /// <param name="c">Instancia de Curso a transformar.</param>
        /// <pre>Si c no es null, debe tener un GestorResponsable asignado y no nulo.</pre>
        /// <pos>Devuelve una nueva instancia de CursoDato con los datos principales del curso y el login de su gestor responsable, o null si c es null.</pos>
        internal CursoDato ACursoDato(Curso c)
        {
            if (c == null)
                return null;

            return new CursoDato(
                c.Codigo,
                c.Titulo,
                c.NumeroHoras,
                Convert.ToDecimal(c.Precio),
                c.Habilitado,
                c.GestorResponsable.Login);
        }

        /// <summary>
        /// Convierte un objeto Capitulo del Modelo de Dominio en su entidad CapituloDato asociada a un curso concreto.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso al que pertenece el capítulo.</param>
        /// <param name="cap">Instancia de Capitulo a transformar.</param>
        /// <pre>codigoCurso debe estar inicializado y no ser vacío si cap no es null.</pre>
        /// <pos>Devuelve una nueva instancia de CapituloDato con clave compuesta (codigoCurso#numero), o null si cap es null.</pos>
        internal CapituloDato ACapituloDato(string codigoCurso, Capitulo cap)
        {
            if (cap == null)
                return null;

            return new CapituloDato(codigoCurso, cap.Numero, cap.Titulo);
        }

        /// <summary>
        /// Convierte una entidad CapituloDato de persistencia en su objeto Capitulo del Modelo de Dominio.
        /// </summary>
        /// <param name="cd">Instancia de CapituloDato a transformar.</param>
        /// <pre>El parámetro cd puede ser null o una instancia válida de CapituloDato.</pre>
        /// <pos>Devuelve una nueva instancia de Capitulo con su número y título si cd no es null; en caso contrario, devuelve null.</pos>
        internal Capitulo ACapitulo(CapituloDato cd)
        {
            if (cd == null)
                return null;

            return new Capitulo(cd.Numero, cd.Titulo);
        }

        /// <summary>
        /// Convierte un objeto Material del Modelo de Dominio en su entidad MaterialDato asociada a un curso y capítulo concretos.
        /// </summary>
        /// <param name="codigoCurso">Código identificador del curso al que pertenece el material.</param>
        /// <param name="numeroCapitulo">Número del capítulo donde se ubica el material.</param>
        /// <param name="m">Instancia de Material a transformar.</param>
        /// <pre>codigoCurso debe estar inicializado y numeroCapitulo debe ser válido si m no es null.</pre>
        /// <pos>Devuelve una nueva instancia de MaterialDato con clave compuesta (codigoCurso#numeroCapitulo#nombreArchivo), o null si m es null.</pos>
        internal MaterialDato AMaterialDato(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (m == null)
                return null;

            return new MaterialDato(codigoCurso, numeroCapitulo, m.NombreArchivo, m.Descripcion, m.Disponible, m.Formato);
        }

        /// <summary>
        /// Convierte una entidad MaterialDato de persistencia en su objeto Material del Modelo de Dominio.
        /// </summary>
        /// <param name="md">Instancia de MaterialDato a transformar.</param>
        /// <pre>El parámetro md puede ser null o una instancia válida de MaterialDato.</pre>
        /// <pos>Devuelve una nueva instancia de Material con descripción, disponibilidad, nombre de archivo y formato si md no es null; en caso contrario, devuelve null.</pos>
        internal Material AMaterial(MaterialDato md)
        {
            if (md == null)
                return null;

            return new Material(md.Descripcion, md.Disponible, md.NombreArchivo, md.Formato);
        }
    }
}