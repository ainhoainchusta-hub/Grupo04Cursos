using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FListadoOrdenadoProfesores : Form
    {
        private readonly List<Profesor> profesores;
        private bool sincronizando;

        public FListadoOrdenadoProfesores()
        {
            InitializeComponent();
        }

        public FListadoOrdenadoProfesores(List<Profesor> listaProfesores) : this()
        {
            this.Text = "Listado Ordenado de Profesores";
            this.profesores = listaProfesores ?? new List<Profesor>();
            this.CancelButton = this.btnCerrar;
            CargarListas(this.profesores);
        }

        private void CargarListas(List<Profesor> ordenados)
        {
            this.lbClaveNss.Items.Clear();
            this.lbNombre.Items.Clear();

            foreach (Profesor p in ordenados)
            {
                this.lbClaveNss.Items.Add($"{p.Login}  |  {p.Nss}");
                this.lbNombre.Items.Add($"{p.Nombre} ({p.Especialidad})");
            }
        }

        private void Sincronizar(ListBox origen, ListBox destino)
        {
            if (sincronizando) return;
            sincronizando = true;
            destino.SelectedIndex = origen.SelectedIndex;
            sincronizando = false;
        }

        private void btnOrdenarClave_Click(object sender, EventArgs e)
        {
            CargarListas(this.profesores.OrderBy(p => p.Login).ThenBy(p => p.Nss).ToList());
        }

        private void btnOrdenarNombre_Click(object sender, EventArgs e)
        {
            CargarListas(this.profesores.OrderBy(p => p.Nombre).ToList());
        }

        private void lbClaveNss_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sincronizar(lbClaveNss, lbNombre);
        }

        private void lbNombre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sincronizar(lbNombre, lbClaveNss);
        }
    }
}
