using MD;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal de navegación secuencial uno a uno sobre la colección de alumnos mediante <see cref="BindingNavigator"/>.
    /// </summary>
    public partial class FRecorridoAlumnos : Form
    {
        private readonly BindingSource bsAlumnos = new BindingSource();

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FRecorridoAlumnos"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos y la barra de navegación quedan inicializados.</post>
        public FRecorridoAlumnos()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el recorrido de alumnos enlazando la colección recibida a los cuadros de texto de solo lectura mediante <see cref="BindingSource"/>.
        /// </summary>
        /// <param name="listaAlumnos">Colección de alumnos que se recorrerán secuencialmente.</param>
        /// <pre>El parámetro listaAlumnos no debe ser null.</pre>
        /// <post>Los controles de código, DNI y nombre quedan enlazados al origen de datos y se deshabilitan las acciones de inserción y borrado en la barra de navegación.</post>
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

        private void FRecorridoAlumnos_Load(object sender, System.EventArgs e)
        {

        }
    }
}
