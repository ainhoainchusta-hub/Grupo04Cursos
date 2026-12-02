using System;
using System.Collections.Generic;
using MD;

namespace Persistencia
{
    public class Persistencia
    {
        private static Transformadores transformadores = new Transformadores();

        public static void Create(Trabajador t)
        {
            if (t == null) throw new ArgumentNullException(nameof(t));
            BD.TablaTrabajadores.Add(transformadores.ATrabajadorDato(t));
        }

        public static Trabajador ReadTrabajador(string login)
        {
            if (!BD.TablaTrabajadores.Contains(login))
                return null;
            return transformadores.ATrabajador(BD.TablaTrabajadores[login]);
        }

        public static bool ExisteProfesorPorNss(string nss)
        {
            foreach (TrabajadorDato td in BD.TablaTrabajadores)
            {
                ProfesorDato pd = td as ProfesorDato;
                if (pd != null && pd.Nss == nss)
                    return true;
            }
            return false;
        }

        public static void Update(Trabajador t)
        {
            if (t == null) throw new ArgumentNullException(nameof(t));
            if (!BD.TablaTrabajadores.Contains(t.Login))
                throw new InvalidOperationException("El trabajador no existe.");

            TrabajadorDato td = BD.TablaTrabajadores[t.Login];
            td.Nombre = t.Nombre;
            td.Psw = t.Contrasena;

            if (td is ProfesorDato && t is Profesor)
                ((ProfesorDato)td).Especialidad = ((Profesor)t).Especialidad;
        }

        public static void DeleteTrabajador(string login)
        {
            List<string> clavesImparte = new List<string>();
            foreach (ImparteDato imp in BD.TablaImparte)
            {
                if (imp.LoginProfesor == login)
                    clavesImparte.Add(imp.Id);
            }
            foreach (string clave in clavesImparte)
                BD.TablaImparte.Remove(clave);

            BD.TablaTrabajadores.Remove(login);
        }

        public static List<Profesor> ReadAllProfesores()
        {
            List<Profesor> lista = new List<Profesor>();
            foreach (TrabajadorDato td in BD.TablaTrabajadores)
            {
                if (td is ProfesorDato)
                    lista.Add((Profesor)transformadores.ATrabajador(td));
            }
            return lista;
        }

        public static void Create(Alumno a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            BD.TablaAlumno.Add(transformadores.AAlumnoDato(a));
        }

        public static Alumno ReadAlumno(string codigoAlumno)
        {
            if (!BD.TablaAlumno.Contains(codigoAlumno))
                return null;
            return transformadores.AAlumno(BD.TablaAlumno[codigoAlumno]);
        }

        public static bool ExisteAlumnoPorDni(string dni)
        {
            foreach (AlumnoDato ad in BD.TablaAlumno)
            {
                if (ad.Dni == dni)
                    return true;
            }
            return false;
        }

        public static void Update(Alumno a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (!BD.TablaAlumno.Contains(a.CodigoAlumno))
                throw new InvalidOperationException("El alumno no existe.");

            AlumnoDato ad = BD.TablaAlumno[a.CodigoAlumno];
            ad.Nombre = a.Nombre;
            ad.Dni = a.Dni;
        }

        public static void DeleteAlumno(string codigoAlumno)
        {
            List<string> clavesMatricula = new List<string>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
            {
                if (mat.CodigoAlumno == codigoAlumno)
                    clavesMatricula.Add(mat.Id);
            }
            foreach (string clave in clavesMatricula)
                BD.TablaMatriculado.Remove(clave);

            BD.TablaAlumno.Remove(codigoAlumno);
        }

        public static List<Alumno> ReadAllAlumnos()
        {
            List<Alumno> lista = new List<Alumno>();
            foreach (AlumnoDato ad in BD.TablaAlumno)
                lista.Add(transformadores.AAlumno(ad));
            return lista;
        }

        public static void Create(Curso c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));

            BD.TablaCursos.Add(transformadores.ACursoDato(c));

            foreach (Profesor p in c.Profesores)
                AsignarProfesorACurso(p.Login, c.Codigo);
        }

        public static Curso ReadCurso(string codigoCurso)
        {
            if (!BD.TablaCursos.Contains(codigoCurso))
                return null;

            CursoDato cd = BD.TablaCursos[codigoCurso];
            Gestor gestor = ReadTrabajador(cd.IdGestor) as Gestor;
            List<Profesor> profesores = ReadProfesoresDeCurso(codigoCurso);

            if (gestor == null || profesores.Count == 0)
                throw new InvalidOperationException("Inconsistencia de datos: el curso no tiene gestor o profesor inicial.");

            Curso curso = new Curso(cd.Id, cd.Titulo, cd.NumeroHoras, Convert.ToDouble(cd.Precio), gestor, profesores[0]);

            for (int i = 1; i < profesores.Count; i++)
                curso.AsignarProfesor(profesores[i]);

            if (cd.Habilitado && !curso.Habilitado)
                curso.Habilitar(gestor);
            else if (!cd.Habilitado && curso.Habilitado)
                curso.Deshabilitar(gestor);

            foreach (Alumno alumno in ReadAlumnosDeCurso(codigoCurso))
                curso.MatricularAlumno(alumno);

            foreach (Capitulo cap in ReadCapitulosDeCurso(codigoCurso))
                curso.AgregarCapitulo(cap);

            return curso;
        }

        public static void Update(Curso c)
        {
            if (c == null) throw new ArgumentNullException(nameof(c));
            if (!BD.TablaCursos.Contains(c.Codigo))
                throw new InvalidOperationException("El curso no existe.");

            CursoDato cd = BD.TablaCursos[c.Codigo];
            cd.Titulo = c.Titulo;
            cd.NumeroHoras = c.NumeroHoras;
            cd.Precio = Convert.ToDecimal(c.Precio);
            cd.Habilitado = c.Habilitado;
        }

        public static void DeleteCurso(string codigoCurso)
        {
            List<string> clavesMat = new List<string>();
            foreach (MaterialDato md in BD.TablaMateriales)
                if (md.CodigoCurso == codigoCurso) clavesMat.Add(md.Id);
            foreach (string clave in clavesMat) BD.TablaMateriales.Remove(clave);

            List<string> clavesCap = new List<string>();
            foreach (CapituloDato cd in BD.TablaCapitulos)
                if (cd.CodigoCurso == codigoCurso) clavesCap.Add(cd.Id);
            foreach (string clave in clavesCap) BD.TablaCapitulos.Remove(clave);

            List<string> clavesImp = new List<string>();
            foreach (ImparteDato imp in BD.TablaImparte)
                if (imp.CodigoCurso == codigoCurso) clavesImp.Add(imp.Id);
            foreach (string clave in clavesImp) BD.TablaImparte.Remove(clave);

            List<string> clavesMatric = new List<string>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
                if (mat.CodigoCurso == codigoCurso) clavesMatric.Add(mat.Id);
            foreach (string clave in clavesMatric) BD.TablaMatriculado.Remove(clave);

            BD.TablaCursos.Remove(codigoCurso);
        }

        public static List<Curso> ReadAllCursos()
        {
            List<Curso> lista = new List<Curso>();
            foreach (CursoDato cd in BD.TablaCursos)
                lista.Add(ReadCurso(cd.Id));
            return lista;
        }

        // --- RELACIONES (Imparte / Matriculado) ---

        public static void AsignarProfesorACurso(string loginProfesor, string codigoCurso)
        {
            string clave = ImparteDato.GenerarClave(loginProfesor, codigoCurso);
            if (!BD.TablaImparte.Contains(clave))
                BD.TablaImparte.Add(new ImparteDato(loginProfesor, codigoCurso));
        }

        public static void DesasignarProfesorDeCurso(string loginProfesor, string codigoCurso)
        {
            string clave = ImparteDato.GenerarClave(loginProfesor, codigoCurso);
            BD.TablaImparte.Remove(clave);
        }

        public static List<Curso> ReadCursosDeProfesor(string loginProfesor)
        {
            List<Curso> lista = new List<Curso>();
            foreach (ImparteDato imp in BD.TablaImparte)
            {
                if (imp.LoginProfesor == loginProfesor)
                {
                    Curso c = ReadCurso(imp.CodigoCurso);
                    if (c != null) lista.Add(c);
                }
            }
            return lista;
        }

        public static void MatricularAlumnoEnCurso(string codigoAlumno, string codigoCurso)
        {
            string clave = MatriculadoDato.GenerarClave(codigoAlumno, codigoCurso);
            if (!BD.TablaMatriculado.Contains(clave))
                BD.TablaMatriculado.Add(new MatriculadoDato(codigoAlumno, codigoCurso));
        }

        public static void DesmatricularAlumnoDeCurso(string codigoAlumno, string codigoCurso)
        {
            string clave = MatriculadoDato.GenerarClave(codigoAlumno, codigoCurso);
            BD.TablaMatriculado.Remove(clave);
        }

        public static List<Curso> ReadCursosDeAlumno(string codigoAlumno)
        {
            List<Curso> lista = new List<Curso>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
            {
                if (mat.CodigoAlumno == codigoAlumno)
                {
                    Curso c = ReadCurso(mat.CodigoCurso);
                    if (c != null) lista.Add(c);
                }
            }
            return lista;
        }

        // --- CAPÍTULOS ---

        public static void CreateCapitulo(string codigoCurso, Capitulo cap)
        {
            if (cap == null) throw new ArgumentNullException(nameof(cap));
            BD.TablaCapitulos.Add(transformadores.ACapituloDato(codigoCurso, cap));
        }

        public static List<Capitulo> ReadCapitulosDeCurso(string codigoCurso)
        {
            List<Capitulo> lista = new List<Capitulo>();
            foreach (CapituloDato cd in BD.TablaCapitulos)
            {
                if (cd.CodigoCurso == codigoCurso)
                {
                    Capitulo cap = transformadores.ACapitulo(cd);
                    foreach (Material m in ReadMaterialesDeCapitulo(codigoCurso, cap.Numero))
                        cap.AgregarMaterial(m);
                    lista.Add(cap);
                }
            }
            lista.Sort();
            return lista;
        }

        public static void UpdateCapitulo(string codigoCurso, Capitulo cap)
        {
            if (cap == null) throw new ArgumentNullException(nameof(cap));
            string clave = CapituloDato.GenerarClave(codigoCurso, cap.Numero);
            if (!BD.TablaCapitulos.Contains(clave))
                throw new InvalidOperationException("El capítulo no existe.");

            BD.TablaCapitulos[clave].Titulo = cap.Titulo;
        }

        public static void DeleteCapitulo(string codigoCurso, int numeroCapitulo)
        {
            List<string> clavesMat = new List<string>();
            foreach (MaterialDato md in BD.TablaMateriales)
            {
                if (md.CodigoCurso == codigoCurso && md.NumeroCapitulo == numeroCapitulo)
                    clavesMat.Add(md.Id);
            }
            foreach (string clave in clavesMat)
                BD.TablaMateriales.Remove(clave);

            string claveCap = CapituloDato.GenerarClave(codigoCurso, numeroCapitulo);
            BD.TablaCapitulos.Remove(claveCap);
        }

        public static void CreateMaterial(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            BD.TablaMateriales.Add(transformadores.AMaterialDato(codigoCurso, numeroCapitulo, m));
        }

        public static List<Material> ReadMaterialesDeCapitulo(string codigoCurso, int numeroCapitulo)
        {
            List<Material> lista = new List<Material>();
            foreach (MaterialDato md in BD.TablaMateriales)
            {
                if (md.CodigoCurso == codigoCurso && md.NumeroCapitulo == numeroCapitulo)
                    lista.Add(transformadores.AMaterial(md));
            }
            return lista;
        }

        public static void UpdateMaterial(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (m == null) throw new ArgumentNullException(nameof(m));
            string clave = MaterialDato.GenerarClave(codigoCurso, numeroCapitulo, m.NombreArchivo);
            if (!BD.TablaMateriales.Contains(clave))
                throw new InvalidOperationException("El material no existe.");

            MaterialDato md = BD.TablaMateriales[clave];
            md.Descripcion = m.Descripcion;
            md.Disponible = m.Disponible;
            md.Formato = m.Formato;
        }

        public static void DeleteMaterial(string codigoCurso, int numeroCapitulo, string nombreArchivo)
        {
            string clave = MaterialDato.GenerarClave(codigoCurso, numeroCapitulo, nombreArchivo);
            BD.TablaMateriales.Remove(clave);
        }


        private static List<Profesor> ReadProfesoresDeCurso(string codigoCurso)
        {
            List<Profesor> lista = new List<Profesor>();
            foreach (ImparteDato imp in BD.TablaImparte)
            {
                if (imp.CodigoCurso == codigoCurso)
                {
                    Profesor p = ReadTrabajador(imp.LoginProfesor) as Profesor;
                    if (p != null) lista.Add(p);
                }
            }
            return lista;
        }

        private static List<Alumno> ReadAlumnosDeCurso(string codigoCurso)
        {
            List<Alumno> lista = new List<Alumno>();
            foreach (MatriculadoDato mat in BD.TablaMatriculado)
            {
                if (mat.CodigoCurso == codigoCurso)
                {
                    Alumno a = ReadAlumno(mat.CodigoAlumno);
                    if (a != null) lista.Add(a);
                }
            }
            return lista;
        }
    }
}