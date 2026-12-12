using LN;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FGestor : FPrincipal
    {
        public FGestor()
        {
            InitializeComponent();
        }

        public FGestor(LNG ln) : base(ln)
        {
            InitializeComponent();

            anadirOpcionAlumno("Dar de alta alumno");
            anadirOpcionAlumno("Dar de baja alumno");
            anadirOpcionAlumno("Obtener todos los alumnos");
            anadirOpcionAlumno("Desmatricular alumno");

            anadirOpcionCursos("Dar de alta curso");
            anadirOpcionCursos("Dar de baja curso");
            anadirOpcionCursos("Habilitar curso");
            anadirOpcionCursos("Deshabilitar curso");
            anadirOpcionCursos("Calcular rentabilidad del curso");

            ToolStripMenuItem profesores =
                new ToolStripMenuItem("Profesores");

            profesores.DropDownItems.Add("Dar de alta profesor");
            profesores.DropDownItems.Add("Dar de baja profesor");
            profesores.DropDownItems.Add("Consultar profesor");
            profesores.DropDownItems.Add("Obtener todos los profesores");
            profesores.DropDownItems.Add("Consultar cursos de profesor");
            profesores.DropDownItems.Add("Asignar profesor a curso");
            profesores.DropDownItems.Add("Quitar profesor de curso");

            anadirMenu(profesores);
        }
    }
}