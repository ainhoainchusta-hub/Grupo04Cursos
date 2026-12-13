using MD;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal reutilizable para el alta, consulta, modificación y confirmación de baja de profesores.
    /// </summary>
    public partial class FDatosProfesor : Form
    {
        private readonly Profesor profesor;
        private readonly bool esModificacion;

        /// <summary>
        /// Obtiene el login del profesor sin espacios en blanco laterales.
        /// </summary>
        /// <pre>El control tbLogin debe estar inicializado.</pre>
        /// <post>Devuelve el identificador de acceso limpio mediante Trim().</post>
        public string Login => tbLogin.Text.Trim();

        /// <summary>
        /// Obtiene la contraseña introducida para el alta del profesor.
        /// </summary>
        /// <pre>El control tbContrasena debe estar inicializado.</pre>
        /// <post>Devuelve la cadena introducida en el campo contraseña.</post>
        public string Contrasena => tbContrasena.Text;

        /// <summary>
        /// Obtiene el nombre completo del profesor sin espacios laterales.
        /// </summary>
        /// <pre>El control tbNombre debe estar inicializado.</pre>
        /// <post>Devuelve el nombre limpio mediante Trim().</post>
        public string NombreProfesor => tbNombre.Text.Trim();

        /// <summary>
        /// Obtiene el Número de la Seguridad Social del profesor sin espacios laterales.
        /// </summary>
        /// <pre>El control tbNss debe estar inicializado.</pre>
        /// <post>Devuelve el NSS limpio mediante Trim().</post>
        public string Nss => tbNss.Text.Trim();

        /// <summary>
        /// Obtiene la especialidad docente del profesor sin espacios laterales.
        /// </summary>
        /// <pre>El control tbEspecialidad debe estar inicializado.</pre>
        /// <post>Devuelve la especialidad limpia mediante Trim().</post>
        public string Especialidad => tbEspecialidad.Text.Trim();

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FDatosProfesor"/> y configura los botones predeterminados.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles visuales quedan inicializados con Enter en Aceptar y Esc en Cancelar.</post>
        public FDatosProfesor()
        {
            InitializeComponent();
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        /// <summary>
        /// Inicializa la ficha de profesor en modo alta a partir de un login disponible.
        /// </summary>
        /// <param name="login">Identificador único de acceso asignado al nuevo profesor.</param>
        /// <pre>El parámetro login no debe ser nulo ni vacío.</pre>
        /// <post>Bloquea el campo login y habilita contraseña, nombre, NSS y especialidad para su introducción.</post>
        public FDatosProfesor(string login) : this()
        {
            this.Text = "Alta de Profesor";
            this.tbLogin.Text = login;
            this.tbLogin.ReadOnly = true;
        }

        /// <summary>
        /// Inicializa la ficha de profesor con los datos de un profesor existente para consulta, baja o modificación.
        /// </summary>
        /// <param name="p">Instancia del <see cref="Profesor"/> a visualizar o editar.</param>
        /// <param name="esBaja">Indica si el formulario se abre para confirmar su baja (<c>true</c>).</param>
        /// <param name="esModificacion">Indica si el formulario se abre en modo edición de nombre y especialidad (<c>true</c>).</param>
        /// <pre>El parámetro p no debe ser null.</pre>
        /// <post>Carga los datos ocultando la contraseña, mantiene inmutables login y NSS, y ajusta la edición al modo indicado.</post>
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
