using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FAnadirMaterial : Form
    {
        public string Descripcion => tbDescripcion.Text.Trim();
        public string NombreArchivo => tbNombreArchivo.Text.Trim();
        public bool Disponible => rbDispSi.Checked;
        public FormatoArchivo Formato
        {
            get
            {
                if (rbMp3.Checked) return FormatoArchivo.Mp3;
                if (rbMp4.Checked) return FormatoArchivo.Mp4;
                if (rbJpg.Checked) return FormatoArchivo.Jpg;
                return FormatoArchivo.Pdf;
            }
        }

        public FAnadirMaterial()
        {
            InitializeComponent();
        }

        // Modo Alta de material
        public FAnadirMaterial(string codigoCurso, int numCapitulo) : this()
        {
            this.Text = "Añadir material a capítulo";
            this.tbCurso.Text = codigoCurso;
            this.tbCapitulo.Text = numCapitulo.ToString();
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        // Modo Modificación de material existente
        public FAnadirMaterial(string codigoCurso, int numCapitulo, Material materialExistente) : this(codigoCurso, numCapitulo)
        {
            this.Text = "Modificar material";
            this.tbNombreArchivo.Text = materialExistente.NombreArchivo;
            this.tbNombreArchivo.ReadOnly = true;
            this.tbDescripcion.Text = materialExistente.Descripcion;
            this.rbDispSi.Checked = materialExistente.Disponible;
            this.rbDispNo.Checked = !materialExistente.Disponible;

            this.gbFormato.Enabled = false;
            this.rbMp3.Checked = (materialExistente.Formato == FormatoArchivo.Mp3);
            this.rbMp4.Checked = (materialExistente.Formato == FormatoArchivo.Mp4);
            this.rbJpg.Checked = (materialExistente.Formato == FormatoArchivo.Jpg);
            this.rbPdf.Checked = (materialExistente.Formato == FormatoArchivo.Pdf);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbDescripcion.Text))
            {
                MessageBox.Show("Debe introducir una descripción para el material.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbDescripcion.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbNombreArchivo.Text))
            {
                MessageBox.Show("Debe introducir el nombre del archivo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbNombreArchivo.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
