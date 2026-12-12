namespace Presentacion_windows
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
