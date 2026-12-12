using MD;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FRecorridoAlumnos : Form
    {
        private readonly BindingSource bsAlumnos = new BindingSource();

        public FRecorridoAlumnos()
        {
            InitializeComponent();
        }

        public FRecorridoAlumnos(IEnumerable<Alumno> listaAlumnos) : this()
        {
            this.Text = "Recorrido de Alumnos";
            this.CancelButton = this.btnCerrar;

            bsAlumnos.DataSource = listaAlumnos.ToList();
            bindingNavigator1.BindingSource = bsAlumnos;

            if (bindingNavigator1.AddNewItem != null) bindingNavigator1.AddNewItem.Visible = false;
            if (bindingNavigator1.DeleteItem != null) bindingNavigator1.DeleteItem.Visible = false;

            tbCodigo.DataBindings.Add(new Binding("Text", bsAlumnos, "CodigoAlumno"));
            tbDni.DataBindings.Add(new Binding("Text", bsAlumnos, "Dni"));
            tbNombre.DataBindings.Add(new Binding("Text", bsAlumnos, "Nombre"));
        }
    }
}
