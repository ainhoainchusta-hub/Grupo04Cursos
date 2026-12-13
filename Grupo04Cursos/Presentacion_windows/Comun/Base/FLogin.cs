using ILN;
using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario de inicio de sesión que valida las credenciales del empleado y comprueba que coincida con el rol seleccionado.
    /// </summary>
    public partial class FLogin : Form
    {
        private readonly ILNE ln;
        private Empleado empleadoA;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FLogin"/> y establece el título por defecto de la ventana.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles visuales quedan inicializados y el título se establece en "Loguearse".</post>
        public FLogin()
        {
            InitializeComponent();
            this.Text = "Loguearse";
        }

        /// <summary>
        /// Inicializa el formulario de autenticación vinculándolo con la interfaz de lógica de negocio del empleado.
        /// </summary>
        /// <param name="ln">Instancia de la lógica de negocio general (<see cref="ILNE"/>).</param>
        /// <pre>El parámetro ln no debe ser null.</pre>
        /// <post>El formulario queda listo para autenticar usuarios y vincula la tecla Enter al botón de acceso.</post>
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

        /// <summary>
        /// Obtiene la instancia de <see cref="Empleado"/> (<see cref="Gestor"/> o <see cref="Profesor"/>) que superó la autenticación.
        /// </summary>
        /// <pre>Debe haberse completado una autenticación válida con coincidencia de rol.</pre>
        /// <post>Devuelve el empleado autenticado o null si el inicio de sesión no se completó correctamente.</post>
        public Empleado empleadoAutenticado
        {
            get { return this.empleadoA; }
        }
    }
}
