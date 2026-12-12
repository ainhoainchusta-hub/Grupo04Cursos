
import os

CARPETA_PROYECTO = "."


def guardar_archivo(carpeta, nombre, contenido):
    ruta = os.path.join(carpeta, nombre)
    with open(ruta, "w", encoding="utf-8-sig") as f:
        f.write(contenido)
    print(f"Generado: {nombre}")


def generar_todos(carpeta):
    os.makedirs(carpeta, exist_ok=True)

    # =========================================================================
    # 1. FAnadirMaterial
    # =========================================================================
    f_anadir_material_designer = """namespace Presentacion_windows
{
    partial class FAnadirMaterial
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblCurso = new System.Windows.Forms.Label();
            this.tbCurso = new System.Windows.Forms.TextBox();
            this.lblCapitulo = new System.Windows.Forms.Label();
            this.tbCapitulo = new System.Windows.Forms.TextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.tbDescripcion = new System.Windows.Forms.TextBox();
            this.lblArchivo = new System.Windows.Forms.Label();
            this.tbNombreArchivo = new System.Windows.Forms.TextBox();
            this.gbDisponible = new System.Windows.Forms.GroupBox();
            this.rbDispNo = new System.Windows.Forms.RadioButton();
            this.rbDispSi = new System.Windows.Forms.RadioButton();
            this.gbFormato = new System.Windows.Forms.GroupBox();
            this.rbPdf = new System.Windows.Forms.RadioButton();
            this.rbJpg = new System.Windows.Forms.RadioButton();
            this.rbMp4 = new System.Windows.Forms.RadioButton();
            this.rbMp3 = new System.Windows.Forms.RadioButton();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.gbDisponible.SuspendLayout();
            this.gbFormato.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCurso
            // 
            this.lblCurso.AutoSize = true;
            this.lblCurso.Location = new System.Drawing.Point(20, 20);
            this.lblCurso.Name = "lblCurso";
            this.lblCurso.Size = new System.Drawing.Size(81, 15);
            this.lblCurso.TabIndex = 0;
            this.lblCurso.Text = "Código curso:";
            // 
            // tbCurso
            // 
            this.tbCurso.Location = new System.Drawing.Point(20, 38);
            this.tbCurso.Name = "tbCurso";
            this.tbCurso.ReadOnly = true;
            this.tbCurso.Size = new System.Drawing.Size(140, 23);
            this.tbCurso.TabIndex = 1;
            // 
            // lblCapitulo
            // 
            this.lblCapitulo.AutoSize = true;
            this.lblCapitulo.Location = new System.Drawing.Point(180, 20);
            this.lblCapitulo.Name = "lblCapitulo";
            this.lblCapitulo.Size = new System.Drawing.Size(73, 15);
            this.lblCapitulo.TabIndex = 2;
            this.lblCapitulo.Text = "Nº capítulo:";
            // 
            // tbCapitulo
            // 
            this.tbCapitulo.Location = new System.Drawing.Point(180, 38);
            this.tbCapitulo.Name = "tbCapitulo";
            this.tbCapitulo.ReadOnly = true;
            this.tbCapitulo.Size = new System.Drawing.Size(140, 23);
            this.tbCapitulo.TabIndex = 3;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(20, 74);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(72, 15);
            this.lblDesc.TabIndex = 4;
            this.lblDesc.Text = "Descripción:";
            // 
            // tbDescripcion
            // 
            this.tbDescripcion.Location = new System.Drawing.Point(20, 92);
            this.tbDescripcion.Name = "tbDescripcion";
            this.tbDescripcion.Size = new System.Drawing.Size(300, 23);
            this.tbDescripcion.TabIndex = 5;
            // 
            // lblArchivo
            // 
            this.lblArchivo.AutoSize = true;
            this.lblArchivo.Location = new System.Drawing.Point(20, 128);
            this.lblArchivo.Name = "lblArchivo";
            this.lblArchivo.Size = new System.Drawing.Size(115, 15);
            this.lblArchivo.TabIndex = 6;
            this.lblArchivo.Text = "Nombre del archivo:";
            // 
            // tbNombreArchivo
            // 
            this.tbNombreArchivo.Location = new System.Drawing.Point(20, 146);
            this.tbNombreArchivo.Name = "tbNombreArchivo";
            this.tbNombreArchivo.Size = new System.Drawing.Size(300, 23);
            this.tbNombreArchivo.TabIndex = 7;
            // 
            // gbDisponible
            // 
            this.gbDisponible.Controls.Add(this.rbDispNo);
            this.gbDisponible.Controls.Add(this.rbDispSi);
            this.gbDisponible.Location = new System.Drawing.Point(20, 182);
            this.gbDisponible.Name = "gbDisponible";
            this.gbDisponible.Size = new System.Drawing.Size(300, 52);
            this.gbDisponible.TabIndex = 8;
            this.gbDisponible.TabStop = false;
            this.gbDisponible.Text = "Disponible";
            // 
            // rbDispNo
            // 
            this.rbDispNo.AutoSize = true;
            this.rbDispNo.Location = new System.Drawing.Point(100, 22);
            this.rbDispNo.Name = "rbDispNo";
            this.rbDispNo.Size = new System.Drawing.Size(41, 19);
            this.rbDispNo.TabIndex = 1;
            this.rbDispNo.Text = "No";
            this.rbDispNo.UseVisualStyleBackColor = true;
            // 
            // rbDispSi
            // 
            this.rbDispSi.AutoSize = true;
            this.rbDispSi.Checked = true;
            this.rbDispSi.Location = new System.Drawing.Point(20, 22);
            this.rbDispSi.Name = "rbDispSi";
            this.rbDispSi.Size = new System.Drawing.Size(34, 19);
            this.rbDispSi.TabIndex = 0;
            this.rbDispSi.TabStop = true;
            this.rbDispSi.Text = "Sí";
            this.rbDispSi.UseVisualStyleBackColor = true;
            // 
            // gbFormato
            // 
            this.gbFormato.Controls.Add(this.rbPdf);
            this.gbFormato.Controls.Add(this.rbJpg);
            this.gbFormato.Controls.Add(this.rbMp4);
            this.gbFormato.Controls.Add(this.rbMp3);
            this.gbFormato.Location = new System.Drawing.Point(20, 244);
            this.gbFormato.Name = "gbFormato";
            this.gbFormato.Size = new System.Drawing.Size(300, 55);
            this.gbFormato.TabIndex = 9;
            this.gbFormato.TabStop = false;
            this.gbFormato.Text = "Formato";
            // 
            // rbPdf
            // 
            this.rbPdf.AutoSize = true;
            this.rbPdf.Checked = true;
            this.rbPdf.Location = new System.Drawing.Point(220, 23);
            this.rbPdf.Name = "rbPdf";
            this.rbPdf.Size = new System.Drawing.Size(43, 19);
            this.rbPdf.TabIndex = 3;
            this.rbPdf.TabStop = true;
            this.rbPdf.Text = "pdf";
            this.rbPdf.UseVisualStyleBackColor = true;
            // 
            // rbJpg
            // 
            this.rbJpg.AutoSize = true;
            this.rbJpg.Location = new System.Drawing.Point(155, 23);
            this.rbJpg.Name = "rbJpg";
            this.rbJpg.Size = new System.Drawing.Size(42, 19);
            this.rbJpg.TabIndex = 2;
            this.rbJpg.Text = "jpg";
            this.rbJpg.UseVisualStyleBackColor = true;
            // 
            // rbMp4
            // 
            this.rbMp4.AutoSize = true;
            this.rbMp4.Location = new System.Drawing.Point(85, 23);
            this.rbMp4.Name = "rbMp4";
            this.rbMp4.Size = new System.Drawing.Size(49, 19);
            this.rbMp4.TabIndex = 1;
            this.rbMp4.Text = "mp4";
            this.rbMp4.UseVisualStyleBackColor = true;
            // 
            // rbMp3
            // 
            this.rbMp3.AutoSize = true;
            this.rbMp3.Location = new System.Drawing.Point(18, 23);
            this.rbMp3.Name = "rbMp3";
            this.rbMp3.Size = new System.Drawing.Size(49, 19);
            this.rbMp3.TabIndex = 0;
            this.rbMp3.Text = "mp3";
            this.rbMp3.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(154, 315);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(80, 28);
            this.btnAceptar.TabIndex = 10;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(240, 315);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FAnadirMaterial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(342, 360);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.gbFormato);
            this.Controls.Add(this.gbDisponible);
            this.Controls.Add(this.tbNombreArchivo);
            this.Controls.Add(this.lblArchivo);
            this.Controls.Add(this.tbDescripcion);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.tbCapitulo);
            this.Controls.Add(this.lblCapitulo);
            this.Controls.Add(this.tbCurso);
            this.Controls.Add(this.lblCurso);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FAnadirMaterial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Material";
            this.gbDisponible.ResumeLayout(false);
            this.gbDisponible.PerformLayout();
            this.gbFormato.ResumeLayout(false);
            this.gbFormato.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCurso;
        private System.Windows.Forms.TextBox tbCurso;
        private System.Windows.Forms.Label lblCapitulo;
        private System.Windows.Forms.TextBox tbCapitulo;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox tbDescripcion;
        private System.Windows.Forms.Label lblArchivo;
        private System.Windows.Forms.TextBox tbNombreArchivo;
        private System.Windows.Forms.GroupBox gbDisponible;
        private System.Windows.Forms.RadioButton rbDispNo;
        private System.Windows.Forms.RadioButton rbDispSi;
        private System.Windows.Forms.GroupBox gbFormato;
        private System.Windows.Forms.RadioButton rbPdf;
        private System.Windows.Forms.RadioButton rbJpg;
        private System.Windows.Forms.RadioButton rbMp4;
        private System.Windows.Forms.RadioButton rbMp3;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
"""

    f_anadir_material_cs = """using MD;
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
"""

    # =========================================================================
    # 2. FConfigurarCapitulo
    # =========================================================================
    f_configurar_capitulo_designer = """namespace Presentacion_windows
{
    partial class FConfigurarCapitulo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblCurso = new System.Windows.Forms.Label();
            this.tbCurso = new System.Windows.Forms.TextBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.tbNumero = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tbTitulo = new System.Windows.Forms.TextBox();
            this.gbMateriales = new System.Windows.Forms.GroupBox();
            this.lbMateriales = new System.Windows.Forms.ListBox();
            this.btnAnadirMaterial = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.gbMateriales.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCurso
            // 
            this.lblCurso.AutoSize = true;
            this.lblCurso.Location = new System.Drawing.Point(20, 20);
            this.lblCurso.Name = "lblCurso";
            this.lblCurso.Size = new System.Drawing.Size(81, 15);
            this.lblCurso.TabIndex = 0;
            this.lblCurso.Text = "Código curso:";
            // 
            // tbCurso
            // 
            this.tbCurso.Location = new System.Drawing.Point(20, 38);
            this.tbCurso.Name = "tbCurso";
            this.tbCurso.ReadOnly = true;
            this.tbCurso.Size = new System.Drawing.Size(160, 23);
            this.tbCurso.TabIndex = 1;
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Location = new System.Drawing.Point(200, 20);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(90, 15);
            this.lblNumero.TabIndex = 2;
            this.lblNumero.Text = "Nº de capítulo:";
            // 
            // tbNumero
            // 
            this.tbNumero.Location = new System.Drawing.Point(200, 38);
            this.tbNumero.Name = "tbNumero";
            this.tbNumero.Size = new System.Drawing.Size(160, 23);
            this.tbNumero.TabIndex = 3;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 74);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(40, 15);
            this.lblTitulo.TabIndex = 4;
            this.lblTitulo.Text = "Título:";
            // 
            // tbTitulo
            // 
            this.tbTitulo.Location = new System.Drawing.Point(20, 92);
            this.tbTitulo.Name = "tbTitulo";
            this.tbTitulo.Size = new System.Drawing.Size(340, 23);
            this.tbTitulo.TabIndex = 5;
            // 
            // gbMateriales
            // 
            this.gbMateriales.Controls.Add(this.lbMateriales);
            this.gbMateriales.Location = new System.Drawing.Point(20, 128);
            this.gbMateriales.Name = "gbMateriales";
            this.gbMateriales.Size = new System.Drawing.Size(340, 140);
            this.gbMateriales.TabIndex = 6;
            this.gbMateriales.TabStop = false;
            this.gbMateriales.Text = "Materiales";
            // 
            // lbMateriales
            // 
            this.lbMateriales.FormattingEnabled = true;
            this.lbMateriales.ItemHeight = 15;
            this.lbMateriales.Location = new System.Drawing.Point(12, 22);
            this.lbMateriales.Name = "lbMateriales";
            this.lbMateriales.Size = new System.Drawing.Size(316, 109);
            this.lbMateriales.TabIndex = 0;
            // 
            // btnAnadirMaterial
            // 
            this.btnAnadirMaterial.Location = new System.Drawing.Point(20, 282);
            this.btnAnadirMaterial.Name = "btnAnadirMaterial";
            this.btnAnadirMaterial.Size = new System.Drawing.Size(120, 28);
            this.btnAnadirMaterial.TabIndex = 7;
            this.btnAnadirMaterial.Text = "Añadir material";
            this.btnAnadirMaterial.UseVisualStyleBackColor = true;
            this.btnAnadirMaterial.Click += new System.EventHandler(this.btnAnadirMaterial_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(194, 282);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(80, 28);
            this.btnAceptar.TabIndex = 8;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(280, 282);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FConfigurarCapitulo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 328);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnAnadirMaterial);
            this.Controls.Add(this.gbMateriales);
            this.Controls.Add(this.tbTitulo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.tbNumero);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.tbCurso);
            this.Controls.Add(this.lblCurso);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FConfigurarCapitulo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Capítulo";
            this.gbMateriales.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCurso;
        private System.Windows.Forms.TextBox tbCurso;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.TextBox tbNumero;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox tbTitulo;
        private System.Windows.Forms.GroupBox gbMateriales;
        private System.Windows.Forms.ListBox lbMateriales;
        private System.Windows.Forms.Button btnAnadirMaterial;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
"""

    f_configurar_capitulo_cs = """using MD;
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
"""

    # =========================================================================
    # 3. FCurso
    # =========================================================================
    f_curso_designer = """namespace Presentacion_windows
{
    partial class FCurso
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblCodigo = new System.Windows.Forms.Label();
            this.tbCodigo = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tbTitulo = new System.Windows.Forms.TextBox();
            this.lblHoras = new System.Windows.Forms.Label();
            this.tbHoras = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.tbPrecio = new System.Windows.Forms.TextBox();
            this.gbHabilitado = new System.Windows.Forms.GroupBox();
            this.rbNo = new System.Windows.Forms.RadioButton();
            this.rbSi = new System.Windows.Forms.RadioButton();
            this.gbProfesores = new System.Windows.Forms.GroupBox();
            this.lbProfesores = new System.Windows.Forms.ListBox();
            this.btnAnadirProfesor = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.gbHabilitado.SuspendLayout();
            this.gbProfesores.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(20, 20);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(49, 15);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Código:";
            // 
            // tbCodigo
            // 
            this.tbCodigo.Location = new System.Drawing.Point(20, 38);
            this.tbCodigo.Name = "tbCodigo";
            this.tbCodigo.Size = new System.Drawing.Size(140, 23);
            this.tbCodigo.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(180, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(40, 15);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Título:";
            // 
            // tbTitulo
            // 
            this.tbTitulo.Location = new System.Drawing.Point(180, 38);
            this.tbTitulo.Name = "tbTitulo";
            this.tbTitulo.Size = new System.Drawing.Size(220, 23);
            this.tbTitulo.TabIndex = 3;
            // 
            // lblHoras
            // 
            this.lblHoras.AutoSize = true;
            this.lblHoras.Location = new System.Drawing.Point(20, 74);
            this.lblHoras.Name = "lblHoras";
            this.lblHoras.Size = new System.Drawing.Size(41, 15);
            this.lblHoras.TabIndex = 4;
            this.lblHoras.Text = "Horas:";
            // 
            // tbHoras
            // 
            this.tbHoras.Location = new System.Drawing.Point(20, 92);
            this.tbHoras.Name = "tbHoras";
            this.tbHoras.Size = new System.Drawing.Size(100, 23);
            this.tbHoras.TabIndex = 5;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(140, 74);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(43, 15);
            this.lblPrecio.TabIndex = 6;
            this.lblPrecio.Text = "Precio:";
            // 
            // tbPrecio
            // 
            this.tbPrecio.Location = new System.Drawing.Point(140, 92);
            this.tbPrecio.Name = "tbPrecio";
            this.tbPrecio.Size = new System.Drawing.Size(100, 23);
            this.tbPrecio.TabIndex = 7;
            // 
            // gbHabilitado
            // 
            this.gbHabilitado.Controls.Add(this.rbNo);
            this.gbHabilitado.Controls.Add(this.rbSi);
            this.gbHabilitado.Location = new System.Drawing.Point(260, 70);
            this.gbHabilitado.Name = "gbHabilitado";
            this.gbHabilitado.Size = new System.Drawing.Size(140, 48);
            this.gbHabilitado.TabIndex = 8;
            this.gbHabilitado.TabStop = false;
            this.gbHabilitado.Text = "Habilitado";
            // 
            // rbNo
            // 
            this.rbNo.AutoSize = true;
            this.rbNo.Location = new System.Drawing.Point(75, 20);
            this.rbNo.Name = "rbNo";
            this.rbNo.Size = new System.Drawing.Size(41, 19);
            this.rbNo.TabIndex = 1;
            this.rbNo.Text = "No";
            this.rbNo.UseVisualStyleBackColor = true;
            // 
            // rbSi
            // 
            this.rbSi.AutoSize = true;
            this.rbSi.Checked = true;
            this.rbSi.Location = new System.Drawing.Point(15, 20);
            this.rbSi.Name = "rbSi";
            this.rbSi.Size = new System.Drawing.Size(34, 19);
            this.rbSi.TabIndex = 0;
            this.rbSi.TabStop = true;
            this.rbSi.Text = "Sí";
            this.rbSi.UseVisualStyleBackColor = true;
            // 
            // gbProfesores
            // 
            this.gbProfesores.Controls.Add(this.lbProfesores);
            this.gbProfesores.Location = new System.Drawing.Point(20, 130);
            this.gbProfesores.Name = "gbProfesores";
            this.gbProfesores.Size = new System.Drawing.Size(380, 135);
            this.gbProfesores.TabIndex = 9;
            this.gbProfesores.TabStop = false;
            this.gbProfesores.Text = "Profesores";
            // 
            // lbProfesores
            // 
            this.lbProfesores.FormattingEnabled = true;
            this.lbProfesores.ItemHeight = 15;
            this.lbProfesores.Location = new System.Drawing.Point(12, 22);
            this.lbProfesores.Name = "lbProfesores";
            this.lbProfesores.Size = new System.Drawing.Size(356, 94);
            this.lbProfesores.TabIndex = 0;
            // 
            // btnAnadirProfesor
            // 
            this.btnAnadirProfesor.Location = new System.Drawing.Point(20, 280);
            this.btnAnadirProfesor.Name = "btnAnadirProfesor";
            this.btnAnadirProfesor.Size = new System.Drawing.Size(120, 28);
            this.btnAnadirProfesor.TabIndex = 10;
            this.btnAnadirProfesor.Text = "Añadir profesor";
            this.btnAnadirProfesor.UseVisualStyleBackColor = true;
            this.btnAnadirProfesor.Click += new System.EventHandler(this.btnAnadirProfesor_Click);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(234, 280);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(80, 28);
            this.btnAceptar.TabIndex = 11;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(320, 280);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.TabIndex = 12;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FCurso
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(422, 326);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnAnadirProfesor);
            this.Controls.Add(this.gbProfesores);
            this.Controls.Add(this.gbHabilitado);
            this.Controls.Add(this.tbPrecio);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.tbHoras);
            this.Controls.Add(this.lblHoras);
            this.Controls.Add(this.tbTitulo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.tbCodigo);
            this.Controls.Add(this.lblCodigo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FCurso";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Curso";
            this.gbHabilitado.ResumeLayout(false);
            this.gbHabilitado.PerformLayout();
            this.gbProfesores.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox tbCodigo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox tbTitulo;
        private System.Windows.Forms.Label lblHoras;
        private System.Windows.Forms.TextBox tbHoras;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.TextBox tbPrecio;
        private System.Windows.Forms.GroupBox gbHabilitado;
        private System.Windows.Forms.RadioButton rbNo;
        private System.Windows.Forms.RadioButton rbSi;
        private System.Windows.Forms.GroupBox gbProfesores;
        private System.Windows.Forms.ListBox lbProfesores;
        private System.Windows.Forms.Button btnAnadirProfesor;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
"""

    f_curso_cs = """using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FCurso : Form
    {
        private readonly Curso cursoExistente;
        private readonly List<Profesor> profesoresDisponibles;
        private readonly List<Profesor> profesoresSeleccionados = new List<Profesor>();

        public Curso CursoDatos { get; private set; }
        public List<Profesor> ProfesoresSeleccionados
        {
            get { return new List<Profesor>(profesoresSeleccionados); }
        }
        public bool HabilitadoSeleccionado
        {
            get { return rbSi.Checked; }
        }

        public FCurso()
        {
            InitializeComponent();
        }

        // Constructor para ALTA (recibe código comprobado y lista de profesores disponibles para asignar)
        public FCurso(string codigoCurso, IEnumerable<Profesor> profesoresSistema) : this()
        {
            this.Text = "Alta de curso";
            this.tbCodigo.Text = codigoCurso;
            this.tbCodigo.ReadOnly = true;
            this.profesoresDisponibles = profesoresSistema.ToList();

            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        // Constructor para BAJA (esBaja = true) o CONSULTA (esBaja = false)
        public FCurso(Curso curso, bool esBaja) : this()
        {
            this.cursoExistente = curso ?? throw new ArgumentNullException(nameof(curso));
            this.CursoDatos = curso;

            this.tbCodigo.Text = curso.Codigo;
            this.tbTitulo.Text = curso.Titulo;
            this.tbHoras.Text = curso.NumeroHoras.ToString();
            this.tbPrecio.Text = curso.Precio.ToString();
            this.rbSi.Checked = curso.Habilitado;
            this.rbNo.Checked = !curso.Habilitado;

            foreach (Profesor p in curso.Profesores)
            {
                profesoresSeleccionados.Add(p);
                lbProfesores.Items.Add($"{p.Login} - {p.Nombre}");
            }

            this.tbCodigo.ReadOnly = true;
            this.tbTitulo.ReadOnly = true;
            this.tbHoras.ReadOnly = true;
            this.tbPrecio.ReadOnly = true;
            this.gbHabilitado.Enabled = false;
            this.btnAnadirProfesor.Visible = false;
            this.CancelButton = this.btnCancelar;

            if (esBaja)
            {
                this.Text = "Baja de curso";
                this.AcceptButton = this.btnAceptar;
            }
            else
            {
                this.Text = "Datos de curso";
                this.btnAceptar.Visible = false;
                this.btnCancelar.Text = "Cerrar";
            }
        }

        private void btnAnadirProfesor_Click(object sender, EventArgs e)
        {
            var pendientes = profesoresDisponibles
                .Where(p => !profesoresSeleccionados.Any(sel => sel.Login == p.Login))
                .ToList();

            if (pendientes.Count == 0)
            {
                MessageBox.Show("No quedan más profesores disponibles para asignar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FSeleccionCombo fSel = new FSeleccionCombo(
                "Añadir profesor al curso",
                "Login:",
                "Nombre:",
                pendientes.Cast<object>(),
                "Login",
                obj => ((Profesor)obj).Nombre + " (" + ((Profesor)obj).Especialidad + ")",
                true))
            {
                if (fSel.ShowDialog() == DialogResult.OK && fSel.ElementoSeleccionado is Profesor prof)
                {
                    profesoresSeleccionados.Add(prof);
                    lbProfesores.Items.Add($"{prof.Login} - {prof.Nombre}");
                }
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (cursoExistente == null)
            {
                if (string.IsNullOrWhiteSpace(tbTitulo.Text))
                {
                    MessageBox.Show("Debe introducir el título del curso.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbTitulo.Focus();
                    return;
                }

                if (!int.TryParse(tbHoras.Text.Trim(), out int horas) || horas <= 0)
                {
                    MessageBox.Show("Las horas deben ser un número entero mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbHoras.Focus();
                    return;
                }

                if (!double.TryParse(tbPrecio.Text.Trim(), out double precio) || precio < 0)
                {
                    MessageBox.Show("El precio debe ser un número mayor o igual que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbPrecio.Focus();
                    return;
                }

                if (profesoresSeleccionados.Count == 0)
                {
                    MessageBox.Show("Todo curso debe tener al menos un profesor asignado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Se crea un contenedor temporal con los datos validados; FGestor lo persistirá vía ILNG
                this.CursoDatos = new Curso(
                    tbCodigo.Text.Trim(),
                    tbTitulo.Text.Trim(),
                    horas,
                    precio,
                    new Gestor("tmp", "tmp", "tmp"),
                    profesoresSeleccionados[0],
                    rbSi.Checked
                );
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
"""

    # =========================================================================
    # 4. FMaestroDetalleCursos
    # =========================================================================
    f_maestro_detalle_designer = """namespace Presentacion_windows
{
    partial class FMaestroDetalleCursos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnOrdCodigo = new System.Windows.Forms.Button();
            this.btnOrdTitulo = new System.Windows.Forms.Button();
            this.btnOrdHoras = new System.Windows.Forms.Button();
            this.btnOrdPrecio = new System.Windows.Forms.Button();
            this.dgvCursos = new System.Windows.Forms.DataGridView();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOrdCodigo
            // 
            this.btnOrdCodigo.Location = new System.Drawing.Point(16, 15);
            this.btnOrdCodigo.Name = "btnOrdCodigo";
            this.btnOrdCodigo.Size = new System.Drawing.Size(145, 28);
            this.btnOrdCodigo.TabIndex = 0;
            this.btnOrdCodigo.Text = "Ordenar por Código";
            this.btnOrdCodigo.UseVisualStyleBackColor = true;
            this.btnOrdCodigo.Click += new System.EventHandler(this.btnOrdCodigo_Click);
            // 
            // btnOrdTitulo
            // 
            this.btnOrdTitulo.Location = new System.Drawing.Point(170, 15);
            this.btnOrdTitulo.Name = "btnOrdTitulo";
            this.btnOrdTitulo.Size = new System.Drawing.Size(145, 28);
            this.btnOrdTitulo.TabIndex = 1;
            this.btnOrdTitulo.Text = "Ordenar por Título";
            this.btnOrdTitulo.UseVisualStyleBackColor = true;
            this.btnOrdTitulo.Click += new System.EventHandler(this.btnOrdTitulo_Click);
            // 
            // btnOrdHoras
            // 
            this.btnOrdHoras.Location = new System.Drawing.Point(324, 15);
            this.btnOrdHoras.Name = "btnOrdHoras";
            this.btnOrdHoras.Size = new System.Drawing.Size(145, 28);
            this.btnOrdHoras.TabIndex = 2;
            this.btnOrdHoras.Text = "Ordenar por Horas";
            this.btnOrdHoras.UseVisualStyleBackColor = true;
            this.btnOrdHoras.Click += new System.EventHandler(this.btnOrdHoras_Click);
            // 
            // btnOrdPrecio
            // 
            this.btnOrdPrecio.Location = new System.Drawing.Point(478, 15);
            this.btnOrdPrecio.Name = "btnOrdPrecio";
            this.btnOrdPrecio.Size = new System.Drawing.Size(145, 28);
            this.btnOrdPrecio.TabIndex = 3;
            this.btnOrdPrecio.Text = "Ordenar por Precio";
            this.btnOrdPrecio.UseVisualStyleBackColor = true;
            this.btnOrdPrecio.Click += new System.EventHandler(this.btnOrdPrecio_Click);
            // 
            // dgvCursos
            // 
            this.dgvCursos.AllowUserToAddRows = false;
            this.dgvCursos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCursos.Location = new System.Drawing.Point(16, 55);
            this.dgvCursos.MultiSelect = false;
            this.dgvCursos.Name = "dgvCursos";
            this.dgvCursos.ReadOnly = true;
            this.dgvCursos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCursos.Size = new System.Drawing.Size(748, 185);
            this.dgvCursos.TabIndex = 4;
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Location = new System.Drawing.Point(16, 252);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(748, 185);
            this.dgvDetalle.TabIndex = 5;
            // 
            // FMaestroDetalleCursos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 455);
            this.Controls.Add(this.dgvDetalle);
            this.Controls.Add(this.dgvCursos);
            this.Controls.Add(this.btnOrdPrecio);
            this.Controls.Add(this.btnOrdHoras);
            this.Controls.Add(this.btnOrdTitulo);
            this.Controls.Add(this.btnOrdCodigo);
            this.Name = "FMaestroDetalleCursos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Listado de Cursos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnOrdCodigo;
        private System.Windows.Forms.Button btnOrdTitulo;
        private System.Windows.Forms.Button btnOrdHoras;
        private System.Windows.Forms.Button btnOrdPrecio;
        private System.Windows.Forms.DataGridView dgvCursos;
        private System.Windows.Forms.DataGridView dgvDetalle;
    }
}
"""

    f_maestro_detalle_cs = """using MD;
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
        }

        // Si dataMemberDetalle es null/vacío, muestra solo la tabla de cursos (listado simple/filtrado).
        // Si es "Capitulos" o "Alumnos", enlaza el segundo DataGridView como maestro-detalle.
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
"""

    # =========================================================================
    # 5. FFiltrarCursos
    # =========================================================================
    f_filtrar_cursos_designer = """namespace Presentacion_windows
{
    partial class FFiltrarCursos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.chkSoloHabilitados = new System.Windows.Forms.CheckBox();
            this.chkPrecioMax = new System.Windows.Forms.CheckBox();
            this.tbPrecioMax = new System.Windows.Forms.TextBox();
            this.chkHorasMin = new System.Windows.Forms.CheckBox();
            this.tbHorasMin = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // chkSoloHabilitados
            // 
            this.chkSoloHabilitados.AutoSize = true;
            this.chkSoloHabilitados.Location = new System.Drawing.Point(22, 22);
            this.chkSoloHabilitados.Name = "chkSoloHabilitados";
            this.chkSoloHabilitados.Size = new System.Drawing.Size(147, 19);
            this.chkSoloHabilitados.TabIndex = 0;
            this.chkSoloHabilitados.Text = "Solo cursos habilitados";
            this.chkSoloHabilitados.UseVisualStyleBackColor = true;
            // 
            // chkPrecioMax
            // 
            this.chkPrecioMax.AutoSize = true;
            this.chkPrecioMax.Location = new System.Drawing.Point(22, 58);
            this.chkPrecioMax.Name = "chkPrecioMax";
            this.chkPrecioMax.Size = new System.Drawing.Size(128, 19);
            this.chkPrecioMax.TabIndex = 1;
            this.chkPrecioMax.Text = "Precio máximo (€):";
            this.chkPrecioMax.UseVisualStyleBackColor = true;
            // 
            // tbPrecioMax
            // 
            this.tbPrecioMax.Location = new System.Drawing.Point(175, 55);
            this.tbPrecioMax.Name = "tbPrecioMax";
            this.tbPrecioMax.Size = new System.Drawing.Size(120, 23);
            this.tbPrecioMax.TabIndex = 2;
            // 
            // chkHorasMin
            // 
            this.chkHorasMin.AutoSize = true;
            this.chkHorasMin.Location = new System.Drawing.Point(22, 95);
            this.chkHorasMin.Name = "chkHorasMin";
            this.chkHorasMin.Size = new System.Drawing.Size(107, 19);
            this.chkHorasMin.TabIndex = 3;
            this.chkHorasMin.Text = "Horas mínimas:";
            this.chkHorasMin.UseVisualStyleBackColor = true;
            // 
            // tbHorasMin
            // 
            this.tbHorasMin.Location = new System.Drawing.Point(175, 92);
            this.tbHorasMin.Name = "tbHorasMin";
            this.tbHorasMin.Size = new System.Drawing.Size(120, 23);
            this.tbHorasMin.TabIndex = 4;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(129, 138);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(80, 28);
            this.btnAceptar.TabIndex = 5;
            this.btnAceptar.Text = "Filtrar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(215, 138);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FFiltrarCursos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(318, 185);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.tbHorasMin);
            this.Controls.Add(this.chkHorasMin);
            this.Controls.Add(this.tbPrecioMax);
            this.Controls.Add(this.chkPrecioMax);
            this.Controls.Add(this.chkSoloHabilitados);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FFiltrarCursos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Filtrar cursos";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox chkSoloHabilitados;
        private System.Windows.Forms.CheckBox chkPrecioMax;
        private System.Windows.Forms.TextBox tbPrecioMax;
        private System.Windows.Forms.CheckBox chkHorasMin;
        private System.Windows.Forms.TextBox tbHorasMin;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
"""

    f_filtrar_cursos_cs = """using MD;
using System;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FFiltrarCursos : Form
    {
        public Predicate<Curso> Criterio { get; private set; }

        public FFiltrarCursos()
        {
            InitializeComponent();
            this.Text = "Filtrar cursos";
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            bool soloHab = chkSoloHabilitados.Checked;
            double precioMax = double.MaxValue;
            int horasMin = 0;

            if (chkPrecioMax.Checked)
            {
                if (!double.TryParse(tbPrecioMax.Text.Trim(), out precioMax) || precioMax < 0)
                {
                    MessageBox.Show("Introduzca un precio máximo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbPrecioMax.Focus();
                    return;
                }
            }

            if (chkHorasMin.Checked)
            {
                if (!int.TryParse(tbHorasMin.Text.Trim(), out horasMin) || horasMin < 0)
                {
                    MessageBox.Show("Introduzca un número mínimo de horas válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbHorasMin.Focus();
                    return;
                }
            }

            this.Criterio = c =>
                (!soloHab || c.Habilitado) &&
                (!chkPrecioMax.Checked || c.Precio <= precioMax) &&
                (!chkHorasMin.Checked || c.NumeroHoras >= horasMin);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
"""

    # Escribir los 10 archivos
    guardar_archivo(carpeta, "FAnadirMaterial.Designer.cs", f_anadir_material_designer)
    guardar_archivo(carpeta, "FAnadirMaterial.cs", f_anadir_material_cs)

    guardar_archivo(carpeta, "FConfigurarCapitulo.Designer.cs", f_configurar_capitulo_designer)
    guardar_archivo(carpeta, "FConfigurarCapitulo.cs", f_configurar_capitulo_cs)

    guardar_archivo(carpeta, "FCurso.Designer.cs", f_curso_designer)
    guardar_archivo(carpeta, "FCurso.cs", f_curso_cs)

    guardar_archivo(carpeta, "FMaestroDetalleCursos.Designer.cs", f_maestro_detalle_designer)
    guardar_archivo(carpeta, "FMaestroDetalleCursos.cs", f_maestro_detalle_cs)

    guardar_archivo(carpeta, "FFiltrarCursos.Designer.cs", f_filtrar_cursos_designer)
    guardar_archivo(carpeta, "FFiltrarCursos.cs", f_filtrar_cursos_cs)

    print("\n¡Los 5 formularios (10 archivos) se han generado correctamente!")


if __name__ == "__main__":
    generar_todos(CARPETA_PROYECTO)
