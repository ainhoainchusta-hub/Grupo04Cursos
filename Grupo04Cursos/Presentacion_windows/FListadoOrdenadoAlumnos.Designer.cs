namespace Presentacion_windows
{
    partial class FListadoOrdenadoAlumnos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnOrdenarDni = new System.Windows.Forms.Button();
            this.btnOrdenarNombre = new System.Windows.Forms.Button();
            this.lbDni = new System.Windows.Forms.ListBox();
            this.lbNombre = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnOrdenarDni
            // 
            this.btnOrdenarDni.Location = new System.Drawing.Point(230, 90);
            this.btnOrdenarDni.Name = "btnOrdenarDni";
            this.btnOrdenarDni.Size = new System.Drawing.Size(75, 23);
            this.btnOrdenarDni.TabIndex = 0;
            this.btnOrdenarDni.Text = "DNI";
            this.btnOrdenarDni.UseVisualStyleBackColor = true;
            this.btnOrdenarDni.Click += new System.EventHandler(this.btnOrdenarDni_Click);
            // 
            // btnOrdenarNombre
            // 
            this.btnOrdenarNombre.Location = new System.Drawing.Point(230, 222);
            this.btnOrdenarNombre.Name = "btnOrdenarNombre";
            this.btnOrdenarNombre.Size = new System.Drawing.Size(75, 23);
            this.btnOrdenarNombre.TabIndex = 1;
            this.btnOrdenarNombre.Text = "Nombre";
            this.btnOrdenarNombre.UseVisualStyleBackColor = true;
            this.btnOrdenarNombre.Click += new System.EventHandler(this.btnOrdenarNombre_Click);
            // 
            // lbDni
            // 
            this.lbDni.FormattingEnabled = true;
            this.lbDni.Location = new System.Drawing.Point(355, 90);
            this.lbDni.Name = "lbDni";
            this.lbDni.Size = new System.Drawing.Size(120, 95);
            this.lbDni.TabIndex = 2;
            this.lbDni.SelectedIndexChanged += new System.EventHandler(this.lbDni_SelectedIndexChanged);
            // 
            // lbNombre
            // 
            this.lbNombre.FormattingEnabled = true;
            this.lbNombre.Location = new System.Drawing.Point(355, 222);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(120, 95);
            this.lbNombre.TabIndex = 3;
            // 
            // FListadoOrdenadoAlumnos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.lbDni);
            this.Controls.Add(this.btnOrdenarNombre);
            this.Controls.Add(this.btnOrdenarDni);
            this.Name = "FListadoOrdenadoAlumnos";
            this.Text = "FListadoOrdenadoAlumnos";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnOrdenarDni;
        private System.Windows.Forms.Button btnOrdenarNombre;
        private System.Windows.Forms.ListBox lbDni;
        private System.Windows.Forms.ListBox lbNombre;
    }
}