using ILN;
using LN;
using MD;
using Persistencia;

namespace Principal
{
    /// <summary>
    /// Clase auxiliar encargada de inicializar la persistencia con un juego de datos de prueba coherente para gestores, profesores, alumnos, cursos, capítulos y materiales.
    /// </summary>
    public static class DatosPrueba
    {
        /// <summary>
        /// Carga de forma idempotente los registros iniciales de prueba en la capa de persistencia.
        /// </summary>
        /// <param name="p">Instancia de <see cref="IPersistencia"/> donde se almacenarán los datos iniciales.</param>
        /// <pre>El parámetro p no debe ser null.</pre>
        /// <pos>La base de datos en memoria queda poblada con empleados, alumnos, cursos, matrículas, capítulos y materiales de ejemplo.</pos>
        public static void Poblar(IPersistencia p)
        {
            if (p.ReadEmpleado("diego") != null) return;

            Gestor g1 = new Gestor("diego", "1234", "Diego Martínez");
            Gestor g2 = new Gestor("admin", "admin", "Laura Navarro");

            Profesor p1 = new Profesor("luis", "1234", "Luis López", "281234567890", "Inteligencia Artificial");
            Profesor p2 = new Profesor("eva", "1234", "Eva Martínez", "280987654321", "Programación y Datos");
            Profesor p3 = new Profesor("carlos", "1234", "Carlos Ruiz", "284561237890", "Bases de Datos y Cloud");

            p.Create(g1);
            p.Create(g2);
            p.Create(p1);
            p.Create(p2);
            p.Create(p3);

            ILNG lng = new LNG(p, g1);

            lng.darAltaAlumno("A001", "Pepe Sanz", "11111111A");
            lng.darAltaAlumno("A002", "Juana Álvarez", "45646455S");
            lng.darAltaAlumno("A003", "Ana García", "78978922D");
            lng.darAltaAlumno("A004", "Marcos Torres", "32165498F");

            lng.darAltaCurso("4220", "Inteligencia Artificial para todos", 30, 250.0, p1.Login);
            lng.asignarProfesorACurso(p2.Login, "4220");
            if (!lng.obtenerEstadoCurso("4220"))
                lng.habilitarCurso("4220");

            lng.darAltaCurso("4240", "Programación en Python", 50, 500.0, p2.Login);
            if (!lng.obtenerEstadoCurso("4240"))
                lng.habilitarCurso("4240");

            lng.darAltaCurso("4280", "Introducción a Cobol", 20, 150.0, p3.Login);
            if (lng.obtenerEstadoCurso("4280"))
                lng.deshabilitarCurso("4280");

            lng.matricularAlumno("A001", "4220");
            lng.matricularAlumno("A002", "4220");
            lng.matricularAlumno("A003", "4240");

            ILNP lnpLuis = new LNP(p, p1);
            lnpLuis.crearCapitulo("4220", 1, "Introducción a la IA");
            lnpLuis.crearCapitulo("4220", 2, "Aprendizaje Automático");
            lnpLuis.anadirMaterial("4220", 1, "Diapositivas Tema 1", true, "tema1_ia.pdf", FormatoArchivo.Pdf);
            lnpLuis.anadirMaterial("4220", 1, "Vídeo borrador (oculto)", false, "borrador.mp4", FormatoArchivo.Mp4);
        }
    }
}
