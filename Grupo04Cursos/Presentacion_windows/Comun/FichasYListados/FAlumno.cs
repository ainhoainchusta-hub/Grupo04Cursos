using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal reutilizable para el alta, consulta, modificación y baja de alumnos.
    /// </summary>
    public partial class FAlumno : Form
    {
        private readonly Alumno alumnoExistente;
        private readonly bool esModificacion;

        /// <summary>
        /// Obtiene la instancia de <see cref="Alumno"/> creada en el alta o consultada/editada en el formulario.
        /// </summary>
        /// <pre>El formulario debe haberse inicializado con un alumno existente o haber superado la validación de alta.</pre>
        /// <post>Devuelve el objeto <see cref="Alumno"/> correspondiente.</post>
        public Alumno AlumnoDatos { get; private set; }

        /// <summary>
        /// Obtiene el nombre introducido o modificado en el cuadro de texto sin espacios laterales.
        /// </summary>
        /// <pre>El control tbNombre debe estar inicializado.</pre>
        /// <post>Devuelve el nombre del alumno limpio mediante Trim().</post>
        public string NombreAlumno => tbNombre.Text.Trim();

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FAlumno"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FAlumno()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa la ficha de alumno en modo alta a partir de un código identificador previamente validado.
        /// </summary>
        /// <param name="codigoAlumno">Código único asignado al nuevo alumno.</param>
        /// <pre>El parámetro codigoAlumno no debe ser nulo ni vacío.</pre>
        /// <post>Configura el título en modo alta, bloquea el campo de código y deja editables el DNI y el nombre.</post>
        public FAlumno(string codigoAlumno) : this()
        {
            this.Text = "Alta de alumno";
            this.tbCodigo.Text = codigoAlumno;
            this.tbCodigo.ReadOnly = true;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        /// <summary>
        /// Inicializa la ficha de alumno con los datos de un alumno existente para consulta, baja o modificación.
        /// </summary>
        /// <param name="alumno">Instancia del <see cref="Alumno"/> cuyos datos se mostrarán.</param>
        /// <param name="esBaja">Indica si el formulario se abre para confirmar la baja del alumno (<c>true</c>).</param>
        /// <param name="esModificacion">Indica si el formulario se abre en modo edición del nombre (<c>true</c>).</param>
        /// <pre>El parámetro alumno no debe ser null.</pre>
        /// <post>Carga los datos del alumno, mantiene inmutables código y DNI, y ajusta la edición y botones según el modo.</post>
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
