namespace Presentacion_windows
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
