using MD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            this.Text = "Alumnos";
            bsAlumnos.DataSource = listaAlumnos.ToList();
            bindingNavigator1.BindingSource = bsAlumnos;

            tbCodigo.DataBindings.Add(new Binding("Text", bsAlumnos, "CodigoAlumno"));
            tbDni.DataBindings.Add(new Binding("Text", bsAlumnos, "Dni"));
            tbNombre.DataBindings.Add(new Binding("Text", bsAlumnos, "Nombre"));
        }
    }
}
