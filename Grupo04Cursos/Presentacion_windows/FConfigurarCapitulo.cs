using MD;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FConfigurarCapitulo : Form
    {
        private readonly bool esEdicion;
        public int NumeroCapitulo { get; private set; }
        public string TituloCapitulo => tbTitulo.Text.Trim();
        public List<Material> MaterialesNuevos { get; } = new List<Material>();

        public FConfigurarCapitulo()
        {
            InitializeComponent();
        }

        // Modo Creación de capítulo (permite ir añadiendo materiales antes de guardar)
        public FConfigurarCapitulo(string codigoCurso) : this()
        {
            this.Text = "Añadir capítulo a curso";
            this.esEdicion = false;
            this.tbCurso.Text = codigoCurso;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        // Modo Configuración / Modificación de capítulo existente
        public FConfigurarCapitulo(string codigoCurso, Capitulo cap) : this()
        {
            this.Text = "Configurar capítulo";
            this.esEdicion = true;
            this.tbCurso.Text = codigoCurso;
            this.tbNumero.Text = cap.Numero.ToString();
            this.tbNumero.ReadOnly = true;
            this.tbTitulo.Text = cap.Titulo;

            foreach (Material m in cap.Materiales)
                lbMateriales.Items.Add($"{m.NombreArchivo} ({m.Formato}) - {m.Descripcion}");

            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        private void btnAnadirMaterial_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbNumero.Text.Trim(), out int numCap) || numCap <= 0)
            {
                MessageBox.Show("Introduzca primero un número de capítulo válido (> 0).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbNumero.Focus();
                return;
            }

            using (FAnadirMaterial fMat = new FAnadirMaterial(tbCurso.Text, numCap))
            {
                if (fMat.ShowDialog() == DialogResult.OK)
                {
                    Material m = new Material(fMat.Descripcion, fMat.Disponible, fMat.NombreArchivo, fMat.Formato);
                    MaterialesNuevos.Add(m);
                    lbMateriales.Items.Add($"{m.NombreArchivo} ({m.Formato}) - {m.Descripcion}");
                }
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(tbNumero.Text.Trim(), out int num) || num <= 0)
            {
                MessageBox.Show("El número de capítulo debe ser mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbNumero.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tbTitulo.Text))
            {
                MessageBox.Show("Debe introducir el título del capítulo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbTitulo.Focus();
                return;
            }

            this.NumeroCapitulo = num;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
