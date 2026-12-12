using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FCurso : Form
    {
        private readonly Curso cursoExistente;
        private readonly List<Profesor> profesoresDisponibles;
        private readonly List<Profesor> profesoresSeleccionados = new List<Profesor>();

        public Curso CursoDatos { get; private set; }
        public List<Profesor> ProfesoresSeleccionados
        {
            get { return new List<Profesor>(profesoresSeleccionados); }
        }
        public bool HabilitadoSeleccionado
        {
            get { return rbSi.Checked; }
        }

        public FCurso()
        {
            InitializeComponent();
        }

        // Constructor para ALTA (recibe código comprobado y lista de profesores disponibles para asignar)
        public FCurso(string codigoCurso, IEnumerable<Profesor> profesoresSistema) : this()
        {
            this.Text = "Alta de curso";
            this.tbCodigo.Text = codigoCurso;
            this.tbCodigo.ReadOnly = true;
            this.profesoresDisponibles = profesoresSistema.ToList();

            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        // Constructor para BAJA (esBaja = true) o CONSULTA (esBaja = false)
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
                obj => ((Profesor)obj).Nombre + " (" + ((Profesor)obj).Especialidad + ")",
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

                // Se crea un contenedor temporal con los datos validados; FGestor lo persistirá vía ILNG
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
