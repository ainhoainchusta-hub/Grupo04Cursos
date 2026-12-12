using LN;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FProfesor : FPrincipal
    {
        public FProfesor() 
        {
            InitializeComponent();
        }

        public FProfesor(LNP ln) : base(ln)
        {
            InitializeComponent();

            ToolStripMenuItem profesor =
                new ToolStripMenuItem("Profesor");

            profesor.DropDownItems.Add("Obtener mi información");
            profesor.DropDownItems.Add("Crear capítulo");
            profesor.DropDownItems.Add("Modificar capítulo");
            profesor.DropDownItems.Add("Eliminar capítulo");
            profesor.DropDownItems.Add("Consultar capítulos");
            profesor.DropDownItems.Add("Añadir material");
            profesor.DropDownItems.Add("Modificar material");
            profesor.DropDownItems.Add("Cambiar disponibilidad del material");
            profesor.DropDownItems.Add("Eliminar material");
            profesor.DropDownItems.Add("Consultar materiales de capítulo");

            anadirMenu(profesor);
        }
    }
}