namespace Presentacion_windows
{
    partial class FPrincipal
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
            this.configuracionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cambioDeUsuarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelCabecera = new System.Windows.Forms.Panel();
            this.lblRolUsuario = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.gbAccesosRapidos = new System.Windows.Forms.GroupBox();
            this.btnRapidoCambiarUsuario = new System.Windows.Forms.Button();
            this.btnRapidoMateriales = new System.Windows.Forms.Button();
            this.btnRapidoCursosHabilitados = new System.Windows.Forms.Button();
            this.btnRapidoMisCursos = new System.Windows.Forms.Button();
            this.btnRapidoConsultarAlumno = new System.Windows.Forms.Button();
            this.btnRapidoMatricular = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.panelCabecera.SuspendLayout();
            this.gbAccesosRapidos.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.alumnoToolStripMenuItem,
            this.cursosToolStripMenuItem,
            this.configuracionToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(784, 24);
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
            this.alumnoToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.alumnoToolStripMenuItem.Text = "Alumnos";
            // 
            // matricularAlumnoEnCursoToolStripMenuItem
            // 
            this.matricularAlumnoEnCursoToolStripMenuItem.Name = "matricularAlumnoEnCursoToolStripMenuItem";
            this.matricularAlumnoEnCursoToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.matricularAlumnoEnCursoToolStripMenuItem.Text = "Matricular alumno en curso";
            this.matricularAlumnoEnCursoToolStripMenuItem.Click += new System.EventHandler(this.matricularAlumnoEnCursoToolStripMenuItem_Click);
            // 
            // consultarAlumnoToolStripMenuItem
            // 
            this.consultarAlumnoToolStripMenuItem.Name = "consultarAlumnoToolStripMenuItem";
            this.consultarAlumnoToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
            this.consultarAlumnoToolStripMenuItem.Text = "Consultar alumno";
            this.consultarAlumnoToolStripMenuItem.Click += new System.EventHandler(this.consultarAlumnoToolStripMenuItem_Click);
            // 
            // consultarCursosDeUnAlumnoToolStripMenuItem
            // 
            this.consultarCursosDeUnAlumnoToolStripMenuItem.Name = "consultarCursosDeUnAlumnoToolStripMenuItem";
            this.consultarCursosDeUnAlumnoToolStripMenuItem.Size = new System.Drawing.Size(239, 22);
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
            this.cursosToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.cursosToolStripMenuItem.Text = "Cursos";
            // 
            // listarMisCursosToolStripMenuItem
            // 
            this.listarMisCursosToolStripMenuItem.Name = "listarMisCursosToolStripMenuItem";
            this.listarMisCursosToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
            this.listarMisCursosToolStripMenuItem.Text = "Listar mis cursos";
            this.listarMisCursosToolStripMenuItem.Click += new System.EventHandler(this.listarMisCursosToolStripMenuItem_Click);
            // 
            // listarCursosHabilitadosToolStripMenuItem
            // 
            this.listarCursosHabilitadosToolStripMenuItem.Name = "listarCursosHabilitadosToolStripMenuItem";
            this.listarCursosHabilitadosToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
            this.listarCursosHabilitadosToolStripMenuItem.Text = "Listar cursos habilitados";
            this.listarCursosHabilitadosToolStripMenuItem.Click += new System.EventHandler(this.listarCursosHabilitadosToolStripMenuItem_Click);
            // 
            // consultarDetalleDeCursoToolStripMenuItem
            // 
            this.consultarDetalleDeCursoToolStripMenuItem.Name = "consultarDetalleDeCursoToolStripMenuItem";
            this.consultarDetalleDeCursoToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
            this.consultarDetalleDeCursoToolStripMenuItem.Text = "Consultar detalle de curso";
            this.consultarDetalleDeCursoToolStripMenuItem.Click += new System.EventHandler(this.consultarDetalleDeCursoToolStripMenuItem_Click);
            // 
            // cOnsultarEstadoDeCursoToolStripMenuItem
            // 
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Name = "cOnsultarEstadoDeCursoToolStripMenuItem";
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Text = "Consultar estado de curso";
            this.cOnsultarEstadoDeCursoToolStripMenuItem.Click += new System.EventHandler(this.cOnsultarEstadoDeCursoToolStripMenuItem_Click);
            // 
            // consultarMaterialesDisponiblesToolStripMenuItem
            // 
            this.consultarMaterialesDisponiblesToolStripMenuItem.Name = "consultarMaterialesDisponiblesToolStripMenuItem";
            this.consultarMaterialesDisponiblesToolStripMenuItem.Size = new System.Drawing.Size(245, 22);
            this.consultarMaterialesDisponiblesToolStripMenuItem.Text = "Consultar materiales disponibles";
            this.consultarMaterialesDisponiblesToolStripMenuItem.Click += new System.EventHandler(this.consultarMaterialesDisponiblesToolStripMenuItem_Click);
            // 
            // configuracionToolStripMenuItem
            // 
            this.configuracionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cambioDeUsuarioToolStripMenuItem});
            this.configuracionToolStripMenuItem.Name = "configuracionToolStripMenuItem";
            this.configuracionToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.configuracionToolStripMenuItem.Text = "Configuración";
            // 
            // cambioDeUsuarioToolStripMenuItem
            // 
            this.cambioDeUsuarioToolStripMenuItem.Name = "cambioDeUsuarioToolStripMenuItem";
            this.cambioDeUsuarioToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.cambioDeUsuarioToolStripMenuItem.Text = "Cambio de usuario";
            this.cambioDeUsuarioToolStripMenuItem.Click += new System.EventHandler(this.cambioDeUsuarioToolStripMenuItem_Click);
            // 
            // panelCabecera
            // 
            this.panelCabecera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCabecera.Controls.Add(this.lblRolUsuario);
            this.panelCabecera.Controls.Add(this.lblBienvenida);
            this.panelCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecera.Location = new System.Drawing.Point(0, 24);
            this.panelCabecera.Name = "panelCabecera";
            this.panelCabecera.Size = new System.Drawing.Size(784, 72);
            this.panelCabecera.TabIndex = 1;
            // 
            // lblRolUsuario
            // 
            this.lblRolUsuario.AutoSize = true;
            this.lblRolUsuario.Location = new System.Drawing.Point(24, 42);
            this.lblRolUsuario.Name = "lblRolUsuario";
            this.lblRolUsuario.Size = new System.Drawing.Size(197, 13);
            this.lblRolUsuario.TabIndex = 1;
            this.lblRolUsuario.Text = "Sistema de Gestión Académica y Cursos";
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenida.Location = new System.Drawing.Point(22, 14);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(132, 20);
            this.lblBienvenida.TabIndex = 0;
            this.lblBienvenida.Text = "Panel Principal ";
            // 
            // gbAccesosRapidos
            // 
            this.gbAccesosRapidos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbAccesosRapidos.Controls.Add(this.btnRapidoCambiarUsuario);
            this.gbAccesosRapidos.Controls.Add(this.btnRapidoMateriales);
            this.gbAccesosRapidos.Controls.Add(this.btnRapidoCursosHabilitados);
            this.gbAccesosRapidos.Controls.Add(this.btnRapidoMisCursos);
            this.gbAccesosRapidos.Controls.Add(this.btnRapidoConsultarAlumno);
            this.gbAccesosRapidos.Controls.Add(this.btnRapidoMatricular);
            this.gbAccesosRapidos.Location = new System.Drawing.Point(24, 116);
            this.gbAccesosRapidos.Name = "gbAccesosRapidos";
            this.gbAccesosRapidos.Size = new System.Drawing.Size(736, 315);
            this.gbAccesosRapidos.TabIndex = 2;
            this.gbAccesosRapidos.TabStop = false;
            this.gbAccesosRapidos.Text = "Accesos rápidos";
            // 
            // btnRapidoCambiarUsuario
            // 
            this.btnRapidoCambiarUsuario.Location = new System.Drawing.Point(498, 168);
            this.btnRapidoCambiarUsuario.Name = "btnRapidoCambiarUsuario";
            this.btnRapidoCambiarUsuario.Size = new System.Drawing.Size(210, 100);
            this.btnRapidoCambiarUsuario.TabIndex = 5;
            this.btnRapidoCambiarUsuario.Text = "Cambiar de usuario";
            this.btnRapidoCambiarUsuario.UseVisualStyleBackColor = true;
            this.btnRapidoCambiarUsuario.Click += new System.EventHandler(this.cambioDeUsuarioToolStripMenuItem_Click);
            // 
            // btnRapidoMateriales
            // 
            this.btnRapidoMateriales.Location = new System.Drawing.Point(263, 168);
            this.btnRapidoMateriales.Name = "btnRapidoMateriales";
            this.btnRapidoMateriales.Size = new System.Drawing.Size(210, 100);
            this.btnRapidoMateriales.TabIndex = 4;
            this.btnRapidoMateriales.Text = "Materiales disponibles";
            this.btnRapidoMateriales.UseVisualStyleBackColor = true;
            this.btnRapidoMateriales.Click += new System.EventHandler(this.consultarMaterialesDisponiblesToolStripMenuItem_Click);
            // 
            // btnRapidoCursosHabilitados
            // 
            this.btnRapidoCursosHabilitados.Location = new System.Drawing.Point(28, 168);
            this.btnRapidoCursosHabilitados.Name = "btnRapidoCursosHabilitados";
            this.btnRapidoCursosHabilitados.Size = new System.Drawing.Size(210, 100);
            this.btnRapidoCursosHabilitados.TabIndex = 3;
            this.btnRapidoCursosHabilitados.Text = "Ver cursos habilitados";
            this.btnRapidoCursosHabilitados.UseVisualStyleBackColor = true;
            this.btnRapidoCursosHabilitados.Click += new System.EventHandler(this.listarCursosHabilitadosToolStripMenuItem_Click);
            // 
            // btnRapidoMisCursos
            // 
            this.btnRapidoMisCursos.Location = new System.Drawing.Point(498, 38);
            this.btnRapidoMisCursos.Name = "btnRapidoMisCursos";
            this.btnRapidoMisCursos.Size = new System.Drawing.Size(210, 100);
            this.btnRapidoMisCursos.TabIndex = 2;
            this.btnRapidoMisCursos.Text = "Listado completo de cursos";
            this.btnRapidoMisCursos.UseVisualStyleBackColor = true;
            this.btnRapidoMisCursos.Click += new System.EventHandler(this.listarMisCursosToolStripMenuItem_Click);
            // 
            // btnRapidoConsultarAlumno
            // 
            this.btnRapidoConsultarAlumno.Location = new System.Drawing.Point(263, 38);
            this.btnRapidoConsultarAlumno.Name = "btnRapidoConsultarAlumno";
            this.btnRapidoConsultarAlumno.Size = new System.Drawing.Size(210, 100);
            this.btnRapidoConsultarAlumno.TabIndex = 1;
            this.btnRapidoConsultarAlumno.Text = "Consultar ficha de alumno";
            this.btnRapidoConsultarAlumno.UseVisualStyleBackColor = true;
            this.btnRapidoConsultarAlumno.Click += new System.EventHandler(this.consultarAlumnoToolStripMenuItem_Click);
            // 
            // btnRapidoMatricular
            // 
            this.btnRapidoMatricular.Location = new System.Drawing.Point(28, 38);
            this.btnRapidoMatricular.Name = "btnRapidoMatricular";
            this.btnRapidoMatricular.Size = new System.Drawing.Size(210, 100);
            this.btnRapidoMatricular.TabIndex = 0;
            this.btnRapidoMatricular.Text = "Matricular alumno en curso";
            this.btnRapidoMatricular.UseVisualStyleBackColor = true;
            this.btnRapidoMatricular.Click += new System.EventHandler(this.matricularAlumnoEnCursoToolStripMenuItem_Click);
            // 
            // FPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.gbAccesosRapidos);
            this.Controls.Add(this.panelCabecera);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "FPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de cursos";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panelCabecera.ResumeLayout(false);
            this.panelCabecera.PerformLayout();
            this.gbAccesosRapidos.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.MenuStrip menuStrip1;
        protected System.Windows.Forms.ToolStripMenuItem alumnoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem matricularAlumnoEnCursoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarAlumnoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarCursosDeUnAlumnoToolStripMenuItem;
        protected System.Windows.Forms.ToolStripMenuItem cursosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarMisCursosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarCursosHabilitadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarDetalleDeCursoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOnsultarEstadoDeCursoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarMaterialesDisponiblesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem configuracionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cambioDeUsuarioToolStripMenuItem;
        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblRolUsuario;
        private System.Windows.Forms.GroupBox gbAccesosRapidos;
        private System.Windows.Forms.Button btnRapidoMatricular;
        private System.Windows.Forms.Button btnRapidoConsultarAlumno;
        private System.Windows.Forms.Button btnRapidoMisCursos;
        private System.Windows.Forms.Button btnRapidoCursosHabilitados;
        private System.Windows.Forms.Button btnRapidoMateriales;
        private System.Windows.Forms.Button btnRapidoCambiarUsuario;
    }
}
