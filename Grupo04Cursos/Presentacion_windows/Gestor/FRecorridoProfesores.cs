using MD;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal de navegación secuencial uno a uno sobre la colección de profesores mediante <see cref="BindingNavigator"/>.
    /// </summary>
    public partial class FRecorridoProfesores : Form
    {
        private readonly BindingSource bsProfesores = new BindingSource();

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FRecorridoProfesores"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos y la barra de navegación quedan inicializados.</post>
        public FRecorridoProfesores()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el recorrido de profesores enlazando la lista recibida a los cuadros de texto mediante <see cref="BindingSource"/>.
        /// </summary>
        /// <param name="listaProfesores">Lista de objetos <see cref="Profesor"/> que se recorrerán secuencialmente.</param>
        /// <pre>El parámetro listaProfesores no debe ser null.</pre>
        /// <post>Los controles de login, nombre, NSS y especialidad quedan enlazados al origen de datos y se deshabilitan las acciones de inserción y borrado en la barra de navegación.</post>
        public FRecorridoProfesores(List<Profesor> listaProfesores) : this()
        {
            this.Text = "Recorrido de Profesores";
            this.CancelButton = this.btnCerrar;

            this.bsProfesores.DataSource = listaProfesores;
            this.bnNavegador.BindingSource = this.bsProfesores;

            if (this.bnNavegador.AddNewItem != null) this.bnNavegador.AddNewItem.Visible = false;
            if (this.bnNavegador.DeleteItem != null) this.bnNavegador.DeleteItem.Visible = false;

            this.tbLogin.DataBindings.Add("Text", this.bsProfesores, "Login");
            this.tbNombre.DataBindings.Add("Text", this.bsProfesores, "Nombre");
            this.tbNss.DataBindings.Add("Text", this.bsProfesores, "Nss");
            this.tbEspecialidad.DataBindings.Add("Text", this.bsProfesores, "Especialidad");
        }

        private void FRecorridoProfesores_Load(object sender, System.EventArgs e)
        {

        }
    }
}
