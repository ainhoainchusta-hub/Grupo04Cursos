using ILN;
using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FLogin : Form
    {
        private readonly ILNE ln;
        private Empleado empleadoA;

        public FLogin()
        {
            InitializeComponent();
            this.Text = "Loguearse";
        }

        public FLogin(ILNE ln) : this()
        {
            this.ln = ln ?? throw new ArgumentNullException(nameof(ln));
            this.AcceptButton = this.button1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.textBox1.Text))
            {
                MessageBox.Show("Debe introducir el login.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(this.textBox2.Text))
            {
                MessageBox.Show("Debe introducir la contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.textBox2.Focus();
                return;
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Debe seleccionar el tipo de empleado (Gestor o Profesor).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Empleado candidato = ln.autenticar(textBox1.Text.Trim(), textBox2.Text);

                if ((radioButton1.Checked && candidato is Gestor) ||
                    (radioButton2.Checked && candidato is Profesor))
                {
                    this.empleadoA = candidato;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    this.empleadoA = null;
                    MessageBox.Show("El usuario no corresponde con el tipo seleccionado.",
                        "Error de autenticación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public Empleado empleadoAutenticado
        {
            get { return this.empleadoA; }
        }
    }
}
