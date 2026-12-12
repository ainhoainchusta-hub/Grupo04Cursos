namespace Presentacion_windows
{
    partial class FAsignarProfesorCurso
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblProf = new System.Windows.Forms.Label();
            this.lblCurso = new System.Windows.Forms.Label();
            this.lblLista = new System.Windows.Forms.Label();
            this.cbProfesores = new System.Windows.Forms.ComboBox();
            this.cbCursos = new System.Windows.Forms.ComboBox();
            this.lbCursosImpartidos = new System.Windows.Forms.ListBox();
            this.btnAsignar = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblProf.AutoSize = true;
            this.lblProf.Location = new System.Drawing.Point(24, 25);
            this.lblProf.Name = "lblProf";
            this.lblProf.Size = new System.Drawing.Size(49, 13);
            this.lblProf.Text = "Profesor:";

            this.lblCurso.AutoSize = true;
            this.lblCurso.Location = new System.Drawing.Point(24, 62);
            this.lblCurso.Name = "lblCurso";
            this.lblCurso.Size = new System.Drawing.Size(37, 13);
            this.lblCurso.Text = "Curso:";

            this.lblLista.AutoSize = true;
            this.lblLista.Location = new System.Drawing.Point(24, 145);
            this.lblLista.Name = "lblLista";
            this.lblLista.Size = new System.Drawing.Size(218, 13);
            this.lblLista.Text = "Cursos que imparte el profesor seleccionado:";

            this.cbProfesores.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbProfesores.Location = new System.Drawing.Point(95, 22);
            this.cbProfesores.Name = "cbProfesores";
            this.cbProfesores.Size = new System.Drawing.Size(330, 21);
            this.cbProfesores.SelectedIndexChanged += new System.EventHandler(this.cbProfesores_SelectedIndexChanged);

            this.cbCursos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCursos.Location = new System.Drawing.Point(95, 59);
            this.cbCursos.Name = "cbCursos";
            this.cbCursos.Size = new System.Drawing.Size(330, 21);

            this.btnAsignar.Location = new System.Drawing.Point(95, 98);
            this.btnAsignar.Name = "btnAsignar";
            this.btnAsignar.Size = new System.Drawing.Size(155, 28);
            this.btnAsignar.Text = "Asignar a Curso";
            this.btnAsignar.Click += new System.EventHandler(this.btnAsignar_Click);

            this.btnQuitar.Location = new System.Drawing.Point(270, 98);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(155, 28);
            this.btnQuitar.Text = "Quitar de Curso";
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);

            this.lbCursosImpartidos.Location = new System.Drawing.Point(24, 165);
            this.lbCursosImpartidos.Name = "lbCursosImpartidos";
            this.lbCursosImpartidos.Size = new System.Drawing.Size(401, 147);

            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnCerrar.Location = new System.Drawing.Point(335, 326);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(90, 28);
            this.btnCerrar.Text = "Cerrar";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 370);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.lbCursosImpartidos);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.btnAsignar);
            this.Controls.Add(this.cbCursos);
            this.Controls.Add(this.cbProfesores);
            this.Controls.Add(this.lblLista);
            this.Controls.Add(this.lblCurso);
            this.Controls.Add(this.lblProf);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FAsignarProfesorCurso";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Asignación Docente y Cursos por Profesor";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblProf;
        private System.Windows.Forms.Label lblCurso;
        private System.Windows.Forms.Label lblLista;
        private System.Windows.Forms.ComboBox cbProfesores;
        private System.Windows.Forms.ComboBox cbCursos;
        private System.Windows.Forms.ListBox lbCursosImpartidos;
        private System.Windows.Forms.Button btnAsignar;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnCerrar;
    }
}
