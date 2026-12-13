using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    /// <summary>
    /// Formulario modal maestro-detalle que muestra una tabla ordenable de cursos y, opcionalmente, una segunda tabla vinculada con sus capítulos o alumnos matriculados.
    /// </summary>
    public partial class FMaestroDetalleCursos : Form
    {
        private List<Curso> cursos;
        private readonly BindingSource bsCursos = new BindingSource();
        private readonly BindingSource bsDetalle = new BindingSource();
        private readonly string propiedadDetalle;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="FMaestroDetalleCursos"/> y configura las cuadrículas en modo solo lectura.
        /// </summary>
        /// <pre>Ninguna.</pre>
        /// <post>Las cuadrículas maestro y detalle quedan inicializadas sin permitir inserción, edición ni borrado directo.</post>
        public FMaestroDetalleCursos()
        {
            InitializeComponent();
            dgvCursos.ReadOnly = true;
            dgvCursos.AllowUserToAddRows = false;
            dgvCursos.AllowUserToDeleteRows = false;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
        }

        /// <summary>
        /// Inicializa el listado maestro-detalle cargando los cursos y vinculando la propiedad de detalle si se especifica.
        /// </summary>
        /// <param name="listaCursos">Colección de cursos que se mostrarán en la cuadrícula principal.</param>
        /// <param name="titulo">Título de la ventana modal.</param>
        /// <param name="dataMemberDetalle">Nombre de la propiedad de colección del curso a mostrar en el detalle (por ejemplo, <c>"Capitulos"</c> o <c>"Alumnos"</c>), o <c>null</c> para mostrar solo cursos.</param>
        /// <pre>El parámetro listaCursos no debe ser null y, si se indica dataMemberDetalle, debe coincidir con una propiedad de colección pública de <see cref="Curso"/>.</pre>
        /// <post>Enlaza la tabla maestro y oculta o vincula la tabla detalle según el parámetro recibido.</post>
        public FMaestroDetalleCursos(IEnumerable<Curso> listaCursos, string titulo, string dataMemberDetalle = null) : this()
        {
            this.Text = titulo;
            this.cursos = listaCursos.ToList();
            this.propiedadDetalle = dataMemberDetalle;

            bsCursos.DataSource = this.cursos;
            dgvCursos.DataSource = bsCursos;

            if (string.IsNullOrWhiteSpace(propiedadDetalle))
            {
                dgvDetalle.Visible = false;
                dgvCursos.Height += dgvDetalle.Height + 10;
            }
            else
            {
                bsDetalle.DataSource = bsCursos;
                bsDetalle.DataMember = propiedadDetalle;
                dgvDetalle.DataSource = bsDetalle;
            }
        }

        private void ActualizarOrden(IEnumerable<Curso> ordenados)
        {
            this.cursos = ordenados.ToList();
            bsCursos.DataSource = this.cursos;
            bsCursos.ResetBindings(false);
        }

        private void btnOrdCodigo_Click(object sender, EventArgs e) => ActualizarOrden(cursos.OrderBy(c => c.Codigo));
        private void btnOrdTitulo_Click(object sender, EventArgs e) => ActualizarOrden(cursos.OrderBy(c => c.Titulo));
        private void btnOrdHoras_Click(object sender, EventArgs e) => ActualizarOrden(cursos.OrderBy(c => c.NumeroHoras));
        private void btnOrdPrecio_Click(object sender, EventArgs e) => ActualizarOrden(cursos.OrderBy(c => c.Precio));
    }
}
