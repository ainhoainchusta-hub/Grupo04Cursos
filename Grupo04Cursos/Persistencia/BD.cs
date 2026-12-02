namespace Persistencia
{
    /// <summary>
    /// Simula la base de datos en memoria del sistema, centralizando el acceso a todas las tablas de entidades y relaciones.
    /// </summary>
    internal class BD
    {
        private static Tabla<string, TrabajadorDato> tablaTrabajadores;
        private static Tabla<string, AlumnoDato> tablaAlumno;
        private static Tabla<string, CursoDato> tablaCursos;
        private static Tabla<string, CapituloDato> tablaCapitulos;
        private static Tabla<string, MaterialDato> tablaMateriales;
        private static Tabla<string, ImparteDato> tablaImparte;
        private static Tabla<string, MatriculadoDato> tablaMatriculado;

        /// <summary>
        /// Obtiene la tabla en memoria que almacena los trabajadores (gestores y profesores) indexados por su login.
        /// </summary>
        /// <pre>Ninguna; si la tabla no ha sido creada todavía, se inicializa automáticamente al acceder a la propiedad.</pre>
        /// <pos>Devuelve la instancia única de Tabla&lt;string, TrabajadorDato&gt; inicializada y no nula.</pos>
        internal static Tabla<string, TrabajadorDato> TablaTrabajadores
        {
            get
            {
                if (tablaTrabajadores == null)
                {
                    tablaTrabajadores = new Tabla<string, TrabajadorDato>();
                }
                return tablaTrabajadores;
            }
        }

        /// <summary>
        /// Obtiene la tabla en memoria que almacena los alumnos registrados en el sistema indexados por su codigoAlumno.
        /// </summary>
        /// <pre>Ninguna; si la tabla no ha sido creada todavía, se inicializa automáticamente al acceder a la propiedad.</pre>
        /// <pos>Devuelve la instancia única de Tabla&lt;string, AlumnoDato&gt; inicializada y no nula.</pos>
        internal static Tabla<string, AlumnoDato> TablaAlumno
        {
            get
            {
                if (tablaAlumno == null)
                {
                    tablaAlumno = new Tabla<string, AlumnoDato>();
                }
                return tablaAlumno;
            }
        }

        /// <summary>
        /// Obtiene la tabla en memoria que almacena los cursos registrados en el sistema indexados por su código.
        /// </summary>
        /// <pre>Ninguna; si la tabla no ha sido creada todavía, se inicializa automáticamente al acceder a la propiedad.</pre>
        /// <pos>Devuelve la instancia única de Tabla&lt;string, CursoDato&gt; inicializada y no nula.</pos>
        internal static Tabla<string, CursoDato> TablaCursos
        {
            get
            {
                if (tablaCursos == null)
                {
                    tablaCursos = new Tabla<string, CursoDato>();
                }
                return tablaCursos;
            }
        }

        /// <summary>
        /// Obtiene la tabla en memoria que almacena los capítulos de los cursos indexados por su clave compuesta (codigoCurso#numero).
        /// </summary>
        /// <pre>Ninguna; si la tabla no ha sido creada todavía, se inicializa automáticamente al acceder a la propiedad.</pre>
        /// <pos>Devuelve la instancia única de Tabla&lt;string, CapituloDato&gt; inicializada y no nula.</pos>
        internal static Tabla<string, CapituloDato> TablaCapitulos
        {
            get
            {
                if (tablaCapitulos == null)
                {
                    tablaCapitulos = new Tabla<string, CapituloDato>();
                }
                return tablaCapitulos;
            }
        }

        /// <summary>
        /// Obtiene la tabla en memoria que almacena los materiales didácticos indexados por su clave compuesta (codigoCurso#numeroCapitulo#nombreArchivo).
        /// </summary>
        /// <pre>Ninguna; si la tabla no ha sido creada todavía, se inicializa automáticamente al acceder a la propiedad.</pre>
        /// <pos>Devuelve la instancia única de Tabla&lt;string, MaterialDato&gt; inicializada y no nula.</pos>
        internal static Tabla<string, MaterialDato> TablaMateriales
        {
            get
            {
                if (tablaMateriales == null)
                {
                    tablaMateriales = new Tabla<string, MaterialDato>();
                }
                return tablaMateriales;
            }
        }

        /// <summary>
        /// Obtiene la tabla en memoria que almacena la relación N:N Imparte entre profesores y cursos (clave loginProfesor#codigoCurso).
        /// </summary>
        /// <pre>Ninguna; si la tabla no ha sido creada todavía, se inicializa automáticamente al acceder a la propiedad.</pre>
        /// <pos>Devuelve la instancia única de Tabla&lt;string, ImparteDato&gt; inicializada y no nula.</pos>
        internal static Tabla<string, ImparteDato> TablaImparte
        {
            get
            {
                if (tablaImparte == null)
                {
                    tablaImparte = new Tabla<string, ImparteDato>();
                }
                return tablaImparte;
            }
        }

        /// <summary>
        /// Obtiene la tabla en memoria que almacena la relación N:N Matriculado entre alumnos y cursos (clave codigoAlumno#codigoCurso).
        /// </summary>
        /// <pre>Ninguna; si la tabla no ha sido creada todavía, se inicializa automáticamente al acceder a la propiedad.</pre>
        /// <pos>Devuelve la instancia única de Tabla&lt;string, MatriculadoDato&gt; inicializada y no nula.</pos>
        internal static Tabla<string, MatriculadoDato> TablaMatriculado
        {
            get
            {
                if (tablaMatriculado == null)
                {
                    tablaMatriculado = new Tabla<string, MatriculadoDato>();
                }
                return tablaMatriculado;
            }
        }
    }
}