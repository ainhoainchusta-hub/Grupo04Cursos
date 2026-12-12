namespace Presentacion_windows
{
    partial class FPrincipal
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.alumnoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.matricularAlumnoEnCursoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarAlumnoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarCursosDeUnAlumnoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cursosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarMisCursosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarCursosHabilitadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarDetalleDeCursoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOnsultarEstadoDeCursoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarMaterialesDisponiblesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.configuraciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambioDeUsuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alumnoToolStripMenuItem,
            this.cursosToolStripMenuItem,
            this.configuraciónToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1067, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // alumnoToolStripMenuItem
            // 
            this.alumnoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.matricularAlumnoEnCursoToolStripMenuItem,
            this.consultarAlumnoToolStripMenuItem,
            this.consultarCursosDeUnAlumnoToolStripMenuItem});
            this.alumnoToolStripMenuItem.Name = "alumnoToolStripMenuItem";
            this.alumnoToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.alumnoToolStripMenuItem.Text = "Alumnos";
            // 
            // matricularAlumnoEnCursoToolStripMenuItem
            // 
            this.matricularAlumnoEnCursoToolStripMenuItem.Name = "matricularAlumnoEnCursoToolStripMenuItem";
            this.matricularAlumnoEnCursoToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.matricularAlumnoEnCursoToolStripMenuItem.Text = "Matricular alumno en curso";
            this.matricularAlumnoEnCursoToolStripMenuItem.Click += new System.EventHandler(this.matricularAlumnoEnCursoToolStripMenuItem_Click);
            // 
            // consultarAlumnoToolStripMenuItem
            // 
            this.consultarAlumnoToolStripMenuItem.Name = "consultarAlumnoToolStripMenuItem";
            this.consultarAlumnoToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.consultarAlumnoToolStripMenuItem.Text = "Consultar alumno";
            this.consultarAlumnoToolStripMenuItem.Click += new System.EventHandler(this.consultarAlumnoToolStripMenuItem_Click);
            // 
            // consultarCursosDeUnAlumnoToolStripMenuItem
            // 
            this.consultarCursosDeUnAlumnoToolStripMenuItem.Name = "consultarCursosDeUnAlumnoToolStripMenuItem";
            this.consultarCursosDeUnAlumnoToolStripMenuItem.Size = new System.Drawing.Size(294, 26);
            this.consultarCursosDeUnAlumnoToolStripMenuItem.Text = "Consultar cursos de un alumno";
            this.consultarCursosDeUnAlumnoToolStripMenuItem.Click += new System.EventHandler(this.consultarCursosDeUnAlumnoToolStripMenuItem_Click);
            // 
            // cursosToolStripMenuItem
            // 
            this.cursosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listarMisCursosToolStripMenuItem,
            this.listarCursosHabilitadosToolStripMenuItem,
            this.consultarDetalleDeCursoToolStripMenuItem,
            this.cOnsultarEstadoDeCursoToolStripMenuItem,
            this.consultarMaterialesDisponiblesToolStripMenuItem});
            this.cursosToolStripMenuItem.Name = "cursosToolStripMenuItem";
            this.cursosToolStripMenuItem.Size = new System.Drawing.Size(66, 24);
            this.cursosToolStripMenuItem.Text = "Cursos";
            // 
            // listarMisCursosToolStripMenuItem
            // 
            this.listarMisCursosToolStripMenuItem.Name = "listarMisCursosToolStripMenuItem";
            this.listarMisCursosToolStripMenuItem.Size = new System.Drawing.Size(307, 26);
            this.listarMisCursosToolStripMenuItem.Text = "Listar mis cursos";
            this.listarMisCursosToolStripMenuItem.Click += new System.EventHandler(this.listarMisCursosToolStripMenuItem_Click);
            // 
            // listarCursosHabilitadosToolStripMenuItem
            // 
            this.listarCursosHabilitadosToolStripMenuItem.Name = "listarCursosHabilitadosToolStripMenuItem";
            this.listarCursosHabilitadosToolStripMenuItem.Size = new System.Drawing.Size(307, 26);
            this.listarCursosHabilitadosToolStripMenuItem.Text = "Listar cursos habilitados";
            this.listarCursosHabilitadosToolStripMenuItem.Click += new System.EventHandler(this.listarCursosHabilitadosToolStripMenuItem_Click);
            // 
            // consultarDetalleDeCursoToolStripMenuItem
            // 
            this.consultarDetalleDeCursoToolStripMenuItem.Name = "consultarDetalleDeCursoToolStripMenuItem";
            this.consultarDetalleDeCursoToolStripMenuItem.Size = new System.Drawing.Size(307, 26);
            this.consultarDetalleDeCursoToolStripMenuItem.Text = "Consultar detalle de curso";
            this.consultarDetalleDeCursoToolStripMenuItem.Click += new System.EventHandler(this.consultarDetalleDeCursoToolStripMenuItem_Click);
            // 
            // cOnsultarEstadoDeCursoToolStripMenuItem
            // 
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Name = "cOnsultarEstadoDeCursoToolStripMenuItem";
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Size = new System.Drawing.Size(307, 26);
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Text = "Consultar estado de curso";
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Click += new System.EventHandler(this.cOnsultarEstadoDeCursoToolStripMenuItem_Click);
            // 
            // consultarMaterialesDisponiblesToolStripMenuItem
            // 
            this.consultarMaterialesDisponiblesToolStripMenuItem.Name = "consultarMaterialesDisponiblesToolStripMenuItem";
            this.consultarMaterialesDisponiblesToolStripMenuItem.Size = new System.Drawing.Size(307, 26);
            this.consultarMaterialesDisponiblesToolStripMenuItem.Text = "Consultar materiales disponibles";
            this.consultarMaterialesDisponiblesToolStripMenuItem.Click += new System.EventHandler(this.consultarMaterialesDisponiblesToolStripMenuItem_Click);
            // 
            // configuraciónToolStripMenuItem
            // 
            this.configuraciónToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cambioDeUsuarioToolStripMenuItem});
            this.configuraciónToolStripMenuItem.Name = "configuraciónToolStripMenuItem";
            this.configuraciónToolStripMenuItem.Size = new System.Drawing.Size(116, 24);
            this.configuraciónToolStripMenuItem.Text = "Configuración";
            // 
            // cambioDeUsuarioToolStripMenuItem
            // 
            this.cambioDeUsuarioToolStripMenuItem.Name = "cambioDeUsuarioToolStripMenuItem";
            this.cambioDeUsuarioToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.cambioDeUsuarioToolStripMenuItem.Text = "Cambio de usuario";
            this.cambioDeUsuarioToolStripMenuItem.Click += new System.EventHandler(this.cambioDeUsuarioToolStripMenuItem_Click);
            // 
            // FPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FPrincipal";
            this.Text = "Form2";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem matricularAlumnoEnCursoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarAlumnoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarCursosDeUnAlumnoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cursosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarMisCursosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarCursosHabilitadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configuraciónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarDetalleDeCursoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOnsultarEstadoDeCursoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarMaterialesDisponiblesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambioDeUsuarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem alumnoToolStripMenuItem;
    }
}