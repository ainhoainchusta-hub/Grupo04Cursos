using MD;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FDatosProfesor : Form
    {
        private readonly Profesor profesor;
        private readonly bool esModificacion;

        public string Login => tbLogin.Text.Trim();
        public string Contrasena => tbContrasena.Text;
        public string NombreProfesor => tbNombre.Text.Trim();
        public string Nss => tbNss.Text.Trim();
        public string Especialidad => tbEspecialidad.Text.Trim();

        public FDatosProfesor()
        {
            InitializeComponent();
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        // Constructor para ALTA
        public FDatosProfesor(string login) : this()
        {
            this.Text = "Alta de Profesor";
            this.tbLogin.Text = login;
            this.tbLogin.ReadOnly = true;
        }

        // Constructor para CONSULTA (false, false), BAJA (true, false) o MODIFICACIÓN (false, true)
        public FDatosProfesor(Profesor p, bool esBaja = false, bool esModificacion = false) : this()
        {
            this.profesor = p ?? throw new ArgumentNullException(nameof(p));
            this.esModificacion = esModificacion;

            this.tbLogin.Text = p.Login;
            this.tbNombre.Text = p.Nombre;
            this.tbNss.Text = p.Nss;
            this.tbEspecialidad.Text = p.Especialidad;

            this.lblContrasena.Visible = false;
            this.tbContrasena.Visible = false;

            this.tbLogin.ReadOnly = true;
            this.tbNss.ReadOnly = true;
            this.tbNombre.ReadOnly = !esModificacion;
            this.tbEspecialidad.ReadOnly = !esModificacion;

            if (esModificacion)
            {
                this.Text = "Modificar Profesor";
                this.btnAceptar.Text = "Guardar";
            }
            else if (esBaja)
            {
                this.Text = "Confirmar Baja de Profesor";
                this.btnAceptar.Text = "Eliminar";
                this.btnAceptar.BackColor = Color.Firebrick;
                this.btnAceptar.ForeColor = Color.White;
            }
            else
            {
                this.Text = "Ficha de Profesor";
                this.btnAceptar.Visible = false;
                this.btnCancelar.Text = "Cerrar";
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (this.profesor == null)
            {
                if (string.IsNullOrWhiteSpace(tbContrasena.Text) ||
                    string.IsNullOrWhiteSpace(tbNombre.Text) ||
                    string.IsNullOrWhiteSpace(tbNss.Text) ||
                    string.IsNullOrWhiteSpace(tbEspecialidad.Text))
                {
                    MessageBox.Show("Debe rellenar todos los campos del profesor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else if (this.esModificacion)
            {
                if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                    string.IsNullOrWhiteSpace(tbEspecialidad.Text))
                {
                    MessageBox.Show("El nombre y la especialidad no pueden estar vacíos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
