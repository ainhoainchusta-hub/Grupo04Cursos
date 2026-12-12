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
    public partial class FAlumno : Form
    {
        private readonly Alumno alumnoExistente;

        public Alumno AlumnoDatos { get; private set; }
        public FAlumno(string codigoAlumno) : this()
        {
            this.Text = "Alta de alumno";
            this.tbCodigo.Text = codigoAlumno;
            this.tbCodigo.ReadOnly = true;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        public FAlumno(Alumno alumno, bool esBaja) : this()
        {
            this.alumnoExistente = alumno ?? throw new ArgumentNullException(nameof(alumno));
            this.AlumnoDatos = alumno;

            this.tbCodigo.Text = alumno.CodigoAlumno;
            this.tbDni.Text = alumno.Dni;
            this.tbNombre.Text = alumno.Nombre;

            this.tbCodigo.ReadOnly = true;
            this.tbDni.ReadOnly = true;
            this.tbNombre.ReadOnly = true;

            this.CancelButton = this.btnCancelar;

            if (esBaja)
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
        public FAlumno()
        {
            InitializeComponent();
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

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
