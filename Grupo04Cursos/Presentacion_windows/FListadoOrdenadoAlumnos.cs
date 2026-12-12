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
    public partial class FListadoOrdenadoAlumnos : Form
    {
        private List<Alumno> alumnos;

        public FListadoOrdenadoAlumnos()
        {
            InitializeComponent();
        }

        public FListadoOrdenadoAlumnos(IEnumerable<Alumno> listaAlumnos, string titulo = "Listado de alumnos") : this()
        {
            this.Text = titulo;
            this.alumnos = listaAlumnos.ToList();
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
            if (lbDni.SelectedIndex >= 0 && lbDni.SelectedIndex < lbNombre.Items.Count)
                lbNombre.SelectedIndex = lbDni.SelectedIndex;
        }
    }
}
