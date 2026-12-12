namespace Presentacion_windows
{
    partial class FListadoOrdenadoProfesores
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
            this.btnOrdenarClave = new System.Windows.Forms.Button();
            this.btnOrdenarNombre = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lbClaveNss = new System.Windows.Forms.ListBox();
            this.lbNombre = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnOrdenarClave
            // 
            this.btnOrdenarClave.Location = new System.Drawing.Point(20, 20);
            this.btnOrdenarClave.Name = "btnOrdenarClave";
            this.btnOrdenarClave.Size = new System.Drawing.Size(220, 30);
            this.btnOrdenarClave.TabIndex = 0;
            this.btnOrdenarClave.Text = "Login / NSS ▲▼";
            this.btnOrdenarClave.UseVisualStyleBackColor = true;
            this.btnOrdenarClave.Click += new System.EventHandler(this.btnOrdenarClave_Click);
            // 
            // btnOrdenarNombre
            // 
            this.btnOrdenarNombre.Location = new System.Drawing.Point(255, 20);
            this.btnOrdenarNombre.Name = "btnOrdenarNombre";
            this.btnOrdenarNombre.Size = new System.Drawing.Size(260, 30);
            this.btnOrdenarNombre.TabIndex = 1;
            this.btnOrdenarNombre.Text = "Nombre (A-Z) ▲▼";
            this.btnOrdenarNombre.UseVisualStyleBackColor = true;
            this.btnOrdenarNombre.Click += new System.EventHandler(this.btnOrdenarNombre_Click);
            // 
            // lbClaveNss
            // 
            this.lbClaveNss.FormattingEnabled = true;
            this.lbClaveNss.Location = new System.Drawing.Point(20, 58);
            this.lbClaveNss.Name = "lbClaveNss";
            this.lbClaveNss.Size = new System.Drawing.Size(220, 225);
            this.lbClaveNss.TabIndex = 2;
            this.lbClaveNss.SelectedIndexChanged += new System.EventHandler(this.lbClaveNss_SelectedIndexChanged);
            // 
            // lbNombre
            // 
            this.lbNombre.FormattingEnabled = true;
            this.lbNombre.Location = new System.Drawing.Point(255, 58);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(260, 225);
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
            // FListadoOrdenadoProfesores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(535, 342);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.lbClaveNss);
            this.Controls.Add(this.btnOrdenarNombre);
            this.Controls.Add(this.btnOrdenarClave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FListadoOrdenadoProfesores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Listado Ordenado de Profesores";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnOrdenarClave;
        private System.Windows.Forms.Button btnOrdenarNombre;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ListBox lbClaveNss;
        private System.Windows.Forms.ListBox lbNombre;
    }
}
