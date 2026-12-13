using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal que muestra el listado completo de profesores en dos listas sincronizadas y permite ordenarlos por clave/NSS o por nombre.
    /// </summary>
    public partial class FListadoOrdenadoProfesores : Form
    {
        private readonly List<Profesor> profesores;
        private bool sincronizando;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FListadoOrdenadoProfesores"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FListadoOrdenadoProfesores()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el listado ordenado cargando la colección de profesores recibida en las listas sincronizadas.
        /// </summary>
        /// <param name="listaProfesores">Lista de objetos <see cref="Profesor"/> que se visualizarán en el formulario.</param>
        /// <pre>Ninguna (si listaProfesores es null, se inicializa una lista vacía).</pre>
        /// <post>Las listas de Login/NSS y Nombre/Especialidad quedan pobladas y la tecla Esc queda vinculada al botón Cerrar.</post>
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

        private void FListadoOrdenadoProfesores_Load(object sender, EventArgs e)
        {

        }
    }
}
