using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal reutilizable para el alta, consulta detallada y confirmación de baja de cursos, incluyendo la asignación inicial de profesores.
    /// </summary>
    public partial class FCurso : Form
    {
        private readonly Curso cursoExistente;
        private readonly List<Profesor> profesoresDisponibles;
        private readonly List<Profesor> profesoresSeleccionados = new List<Profesor>();

        /// <summary>
        /// Obtiene la instancia de <see cref="Curso"/> construida durante el alta o cargada en modo consulta/baja.
        /// </summary>
        /// <pre>El formulario debe haberse inicializado con un curso existente o haber superado las validaciones de alta.</pre>
        /// <post>Devuelve el objeto <see cref="Curso"/> correspondiente.</post>
        public Curso CursoDatos { get; private set; }

        /// <summary>
        /// Obtiene una copia de la lista de profesores asignados al curso en el formulario.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Devuelve una nueva lista con los objetos <see cref="Profesor"/> seleccionados.</post>
        public List<Profesor> ProfesoresSeleccionados => new List<Profesor>(profesoresSeleccionados);

        /// <summary>
        /// Indica si la opción de curso habilitado está marcada en el formulario.
        /// </summary>
        /// <pre>El control rbSi debe estar inicializado.</pre>
        /// <post>Devuelve <c>true</c> si está marcado como habilitado; <c>false</c> en caso contrario.</post>
        public bool HabilitadoSeleccionado => rbSi.Checked;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FCurso"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FCurso()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el formulario de curso en modo alta con el código validado y el catálogo de profesores disponibles.
        /// </summary>
        /// <param name="codigoCurso">Código único asignado al nuevo curso.</param>
        /// <param name="profesoresSistema">Colección de profesores registrados en el sistema disponibles para impartir el curso.</param>
        /// <pre>codigoCurso no debe ser vacío y profesoresSistema no debe ser null.</pre>
        /// <post>Prepara el formulario en modo edición bloqueando el código y cargando los profesores disponibles.</post>
        public FCurso(string codigoCurso, IEnumerable<Profesor> profesoresSistema) : this()
        {
            this.Text = "Alta de curso";
            this.tbCodigo.Text = codigoCurso;
            this.tbCodigo.ReadOnly = true;
            this.profesoresDisponibles = profesoresSistema.ToList();

            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        /// <summary>
        /// Inicializa el formulario de curso con los datos de un curso existente en modo baja o solo lectura.
        /// </summary>
        /// <param name="curso">Instancia del <see cref="Curso"/> a mostrar.</param>
        /// <param name="esBaja">Indica si se abre para confirmar la baja del curso (<c>true</c>) o solo para consulta (<c>false</c>).</param>
        /// <pre>El parámetro curso no debe ser null.</pre>
        /// <post>Muestra todos los atributos, el estado de habilitación y los docentes del curso en modo solo lectura.</post>
        public FCurso(Curso curso, bool esBaja) : this()
        {
            this.cursoExistente = curso ?? throw new ArgumentNullException(nameof(curso));
            this.CursoDatos = curso;

            this.tbCodigo.Text = curso.Codigo;
            this.tbTitulo.Text = curso.Titulo;
            this.tbHoras.Text = curso.NumeroHoras.ToString();
            this.tbPrecio.Text = curso.Precio.ToString();
            this.rbSi.Checked = curso.Habilitado;
            this.rbNo.Checked = !curso.Habilitado;

            foreach (Profesor p in curso.Profesores)
            {
                profesoresSeleccionados.Add(p);
                lbProfesores.Items.Add($"{p.Login} - {p.Nombre}");
            }

            this.tbCodigo.ReadOnly = true;
            this.tbTitulo.ReadOnly = true;
            this.tbHoras.ReadOnly = true;
            this.tbPrecio.ReadOnly = true;
            this.gbHabilitado.Enabled = false;
            this.btnAnadirProfesor.Visible = false;
            this.CancelButton = this.btnCancelar;

            if (esBaja)
            {
                this.Text = "Baja de curso";
                this.AcceptButton = this.btnAceptar;
            }
            else
            {
                this.Text = "Datos de curso";
                this.btnAceptar.Visible = false;
                this.btnCancelar.Text = "Cerrar";
            }
        }

        private void btnAnadirProfesor_Click(object sender, EventArgs e)
        {
            var pendientes = profesoresDisponibles
                .Where(p => !profesoresSeleccionados.Any(sel => sel.Login == p.Login))
                .ToList();

            if (pendientes.Count == 0)
            {
                MessageBox.Show("No quedan más profesores disponibles para asignar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FSeleccionCombo fSel = new FSeleccionCombo(
                "Añadir profesor al curso",
                "Login:",
                "Nombre:",
                pendientes.Cast<object>(),
                "Login",
                obj => $"{((Profesor)obj).Nombre} ({((Profesor)obj).Especialidad})",
                true))
            {
                if (fSel.ShowDialog() == DialogResult.OK && fSel.ElementoSeleccionado is Profesor prof)
                {
                    profesoresSeleccionados.Add(prof);
                    lbProfesores.Items.Add($"{prof.Login} - {prof.Nombre}");
                }
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cursoExistente == null)
            {
                if (string.IsNullOrWhiteSpace(tbTitulo.Text))
                {
                    MessageBox.Show("Debe introducir el título del curso.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbTitulo.Focus();
                    return;
                }

                if (!int.TryParse(tbHoras.Text.Trim(), out int horas) || horas <= 0)
                {
                    MessageBox.Show("Las horas deben ser un número entero mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbHoras.Focus();
                    return;
                }

                if (!double.TryParse(tbPrecio.Text.Trim(), out double precio) || precio < 0)
                {
                    MessageBox.Show("El precio debe ser un número mayor o igual que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbPrecio.Focus();
                    return;
                }

                if (profesoresSeleccionados.Count == 0)
                {
                    MessageBox.Show("Todo curso debe tener al menos un profesor asignado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.CursoDatos = new Curso(
                    tbCodigo.Text.Trim(),
                    tbTitulo.Text.Trim(),
                    horas,
                    precio,
                    new Gestor("tmp", "tmp", "tmp"),
                    profesoresSeleccionados[0],
                    rbSi.Checked
                );
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
