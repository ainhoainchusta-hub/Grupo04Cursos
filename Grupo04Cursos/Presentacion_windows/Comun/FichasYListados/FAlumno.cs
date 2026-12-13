using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FAlumno : Form
    {
        private readonly Alumno alumnoExistente;
        private readonly bool esModificacion;

        public Alumno AlumnoDatos { get; private set; }
        public string NombreAlumno => tbNombre.Text.Trim();

        public FAlumno()
        {
            InitializeComponent();
        }

        // Constructor para ALTA
        public FAlumno(string codigoAlumno) : this()
        {
            this.Text = "Alta de alumno";
            this.tbCodigo.Text = codigoAlumno;
            this.tbCodigo.ReadOnly = true;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        // Constructor para BAJA (esBaja = true), CONSULTA (false, false) o MODIFICACIÓN (false, true)
        public FAlumno(Alumno alumno, bool esBaja, bool esModificacion = false) : this()
        {
            this.alumnoExistente = alumno ?? throw new ArgumentNullException(nameof(alumno));
            this.esModificacion = esModificacion;
            this.AlumnoDatos = alumno;

            this.tbCodigo.Text = alumno.CodigoAlumno;
            this.tbDni.Text = alumno.Dni;
            this.tbNombre.Text = alumno.Nombre;

            this.tbCodigo.ReadOnly = true;
            this.tbDni.ReadOnly = true;
            this.tbNombre.ReadOnly = !esModificacion;

            this.CancelButton = this.btnCancelar;

            if (esModificacion)
            {
                this.Text = "Modificar alumno";
                this.btnAceptar.Text = "Guardar";
                this.AcceptButton = this.btnAceptar;
            }
            else if (esBaja)
            {
                this.Text = "Baja de alumno";
                this.AcceptButton = this.btnAceptar;
            }
            else
            {
                this.Text = "Datos de alumno";
                this.btnAceptar.Visible = false;
                this.btnCancelar.Text = "Cerrar";
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (alumnoExistente == null)
            {
                if (string.IsNullOrWhiteSpace(this.tbDni.Text))
                {
                    MessageBox.Show("Debes introducir el DNI del alumno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.tbDni.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(this.tbNombre.Text))
                {
                    MessageBox.Show("Debes introducir un nombre para el alumno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.tbNombre.Focus();
                    return;
                }

                this.AlumnoDatos = new Alumno(
                    this.tbCodigo.Text.Trim(),
                    this.tbNombre.Text.Trim(),
                    this.tbDni.Text.Trim()
                );
            }
            else if (esModificacion)
            {
                if (string.IsNullOrWhiteSpace(this.tbNombre.Text))
                {
                    MessageBox.Show("El nombre del alumno no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.tbNombre.Focus();
                    return;
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
