using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FMaestroDetalleCursos : Form
    {
        private List<Curso> cursos;
        private readonly BindingSource bsCursos = new BindingSource();
        private readonly BindingSource bsDetalle = new BindingSource();
        private readonly string propiedadDetalle;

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
