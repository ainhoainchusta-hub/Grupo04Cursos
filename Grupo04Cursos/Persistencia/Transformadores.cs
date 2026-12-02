using System;
using MD;

namespace Persistencia
{
    internal class Transformadores
    {
        internal Transformadores()
        {
        }

        internal AlumnoDato AAlumnoDato(Alumno a)
        {
            if (a == null) return null;
            return new AlumnoDato(a.CodigoAlumno, a.Nombre, a.Dni);
        }

        internal Alumno AAlumno(AlumnoDato ad)
        {
            if (ad == null) return null;
            return new Alumno(ad.Id, ad.Nombre, ad.Dni);
        }

        internal TrabajadorDato ATrabajadorDato(Trabajador t)
        {
            if (t == null) return null;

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

        internal Trabajador ATrabajador(TrabajadorDato td)
        {
            if (td == null) return null;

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

        internal CursoDato ACursoDato(Curso c)
        {
            if (c == null) return null;
            return new CursoDato(
                c.Codigo,
                c.Titulo,
                c.NumeroHoras,
                Convert.ToDecimal(c.Precio),
                c.Habilitado,
                c.GestorResponsable.Login);
        }

        internal CapituloDato ACapituloDato(string codigoCurso, Capitulo cap)
        {
            if (cap == null) return null;
            return new CapituloDato(codigoCurso, cap.Numero, cap.Titulo);
        }

        internal Capitulo ACapitulo(CapituloDato cd)
        {
            if (cd == null) return null;
            return new Capitulo(cd.Numero, cd.Titulo);
        }

        internal MaterialDato AMaterialDato(string codigoCurso, int numeroCapitulo, Material m)
        {
            if (m == null) return null;
            return new MaterialDato(codigoCurso, numeroCapitulo, m.NombreArchivo, m.Descripcion, m.Disponible, m.Formato);
        }

        internal Material AMaterial(MaterialDato md)
        {
            if (md == null) return null;
            return new Material(md.Descripcion, md.Disponible, md.NombreArchivo, md.Formato);
        }
    }
}