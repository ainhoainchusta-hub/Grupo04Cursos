using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FListadoOrdenadoAlumnos : Form
    {
        private readonly List<Alumno> alumnos;
        private bool sincronizando;

        public FListadoOrdenadoAlumnos()
        {
            InitializeComponent();
        }

        public FListadoOrdenadoAlumnos(IEnumerable<Alumno> listaAlumnos, string titulo = "Listado de alumnos") : this()
        {
            this.Text = titulo;
            this.alumnos = listaAlumnos.ToList();
            this.CancelButton = this.btnCerrar;
            CargarListas(this.alumnos);
        }

        private void CargarListas(IEnumerable<Alumno> ordenados)
        {
            lbDni.Items.Clear();
            lbNombre.Items.Clear();

            foreach (Alumno a in ordenados)
            {
                lbDni.Items.Add($"{a.Dni} ({a.CodigoAlumno})");
                lbNombre.Items.Add(a.Nombre);
            }
        }

        private void Sincronizar(ListBox origen, ListBox destino)
        {
            if (sincronizando) return;
            sincronizando = true;
            destino.SelectedIndex = origen.SelectedIndex;
            sincronizando = false;
        }

        private void btnOrdenarDni_Click(object sender, EventArgs e)
        {
            CargarListas(alumnos.OrderBy(a => a.Dni));
        }

        private void btnOrdenarNombre_Click(object sender, EventArgs e)
        {
            CargarListas(alumnos.OrderBy(a => a.Nombre));
        }

        private void lbDni_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sincronizar(lbDni, lbNombre);
        }

        private void lbNombre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sincronizar(lbNombre, lbDni);
        }
    }
}
