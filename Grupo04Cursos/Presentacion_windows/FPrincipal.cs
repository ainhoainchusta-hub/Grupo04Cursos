using LN;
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
    public partial class FPrincipal : Form
    {
        protected LNE ln;
        public FPrincipal()
        {
            InitializeComponent();
        }

        public FPrincipal(LNE ln)
        {
            InitializeComponent();
            this.ln = ln;
        }

        private void matricularAlumnoEnCursoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultarAlumnoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultarCursosDeUnAlumnoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listarMisCursosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void listarCursosHabilitadosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultarDetalleDeCursoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cOnsultarEstadoDeCursoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultarMaterialesDisponiblesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cambioDeUsuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambioUsuarioSolicitado = true;
            this.Close();
        }

        public bool CambioUsuarioSolicitado
        {
            get;
            private set;
        }
        protected void anadirOpcionAlumno(string nombre)
        {
            alumnoToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem(nombre));
        }

        protected void anadirOpcionCursos(string nombre)
        {
            cursosToolStripMenuItem.DropDownItems.Add(new ToolStripMenuItem(nombre));
        }
        protected void anadirMenu(ToolStripMenuItem menu)
        {
            menuStrip1.Items.Add(menu);
        }
    }
}