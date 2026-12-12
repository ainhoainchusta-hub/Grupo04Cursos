namespace Presentacion_windows
{
    partial class FListadoOrdenadoAlumnos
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.btnOrdenarDni = new System.Windows.Forms.Button();
            this.btnOrdenarNombre = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lbDni = new System.Windows.Forms.ListBox();
            this.lbNombre = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnOrdenarDni
            // 
            this.btnOrdenarDni.Location = new System.Drawing.Point(20, 20);
            this.btnOrdenarDni.Name = "btnOrdenarDni";
            this.btnOrdenarDni.Size = new System.Drawing.Size(210, 30);
            this.btnOrdenarDni.TabIndex = 0;
            this.btnOrdenarDni.Text = "DNI";
            this.btnOrdenarDni.UseVisualStyleBackColor = true;
            this.btnOrdenarDni.Click += new System.EventHandler(this.btnOrdenarDni_Click);
            // 
            // btnOrdenarNombre
            // 
            this.btnOrdenarNombre.Location = new System.Drawing.Point(245, 20);
            this.btnOrdenarNombre.Name = "btnOrdenarNombre";
            this.btnOrdenarNombre.Size = new System.Drawing.Size(270, 30);
            this.btnOrdenarNombre.TabIndex = 1;
            this.btnOrdenarNombre.Text = "Nombre";
            this.btnOrdenarNombre.UseVisualStyleBackColor = true;
            this.btnOrdenarNombre.Click += new System.EventHandler(this.btnOrdenarNombre_Click);
            // 
            // lbDni
            // 
            this.lbDni.FormattingEnabled = true;
            this.lbDni.Location = new System.Drawing.Point(20, 58);
            this.lbDni.Name = "lbDni";
            this.lbDni.Size = new System.Drawing.Size(210, 225);
            this.lbDni.TabIndex = 2;
            this.lbDni.SelectedIndexChanged += new System.EventHandler(this.lbDni_SelectedIndexChanged);
            // 
            // lbNombre
            // 
            this.lbNombre.FormattingEnabled = true;
            this.lbNombre.Location = new System.Drawing.Point(245, 58);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(270, 225);
            this.lbNombre.TabIndex = 3;
            this.lbNombre.SelectedIndexChanged += new System.EventHandler(this.lbNombre_SelectedIndexChanged);
            // 
            // btnCerrar
            // 
            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnCerrar.Location = new System.Drawing.Point(425, 298);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(90, 28);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // FListadoOrdenadoAlumnos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(535, 342);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.lbDni);
            this.Controls.Add(this.btnOrdenarNombre);
            this.Controls.Add(this.btnOrdenarDni);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FListadoOrdenadoAlumnos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Listado de alumnos";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnOrdenarDni;
        private System.Windows.Forms.Button btnOrdenarNombre;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ListBox lbDni;
        private System.Windows.Forms.ListBox lbNombre;
    }
}
