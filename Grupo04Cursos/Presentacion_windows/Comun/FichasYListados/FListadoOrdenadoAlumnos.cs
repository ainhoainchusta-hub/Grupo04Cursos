using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal que muestra un listado de alumnos en dos listas sincronizadas y permite ordenarlos dinámicamente por DNI o por nombre.
    /// </summary>
    public partial class FListadoOrdenadoAlumnos : Form
    {
        private readonly List<Alumno> alumnos;
        private bool sincronizando;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FListadoOrdenadoAlumnos"/> y carga sus componentes visuales.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Los controles gráficos del formulario quedan inicializados.</post>
        public FListadoOrdenadoAlumnos()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Inicializa el listado ordenado cargando la colección de alumnos recibida y asignando el título de la ventana.
        /// </summary>
        /// <param name="listaAlumnos">Colección de objetos <see cref="Alumno"/> a mostrar.</param>
        /// <param name="titulo">Título descriptivo de la ventana modal.</param>
        /// <pre>El parámetro listaAlumnos no debe ser null.</pre>
        /// <post>Las listas de DNI/código y Nombre quedan pobladas y la tecla Esc queda vinculada al botón Cerrar.</post>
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
