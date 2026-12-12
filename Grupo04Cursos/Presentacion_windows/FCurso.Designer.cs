namespace Presentacion_windows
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
