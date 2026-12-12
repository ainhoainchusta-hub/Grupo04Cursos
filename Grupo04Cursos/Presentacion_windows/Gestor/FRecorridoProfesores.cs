using MD;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FRecorridoProfesores : Form
    {
        private readonly BindingSource bsProfesores = new BindingSource();

        public FRecorridoProfesores()
        {
            InitializeComponent();
        }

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
    }
}
