namespace Presentacion_windows
{
    partial class FRecorridoProfesores
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.bnNavegador = new System.Windows.Forms.BindingNavigator(this.components);
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblNss = new System.Windows.Forms.Label();
            this.lblEspecialidad = new System.Windows.Forms.Label();
            this.tbLogin = new System.Windows.Forms.TextBox();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.tbNss = new System.Windows.Forms.TextBox();
            this.tbEspecialidad = new System.Windows.Forms.TextBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.bnNavegador)).BeginInit();
            this.SuspendLayout();

            this.bnNavegador.AddStandardItems();
            this.bnNavegador.Location = new System.Drawing.Point(0, 0);
            this.bnNavegador.Name = "bnNavegador";
            this.bnNavegador.Size = new System.Drawing.Size(364, 25);

            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(24, 48);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(36, 13);
            this.lblLogin.Text = "Login:";

            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(24, 83);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(47, 13);
            this.lblNombre.Text = "Nombre:";

            this.lblNss.AutoSize = true;
            this.lblNss.Location = new System.Drawing.Point(24, 118);
            this.lblNss.Name = "lblNss";
            this.lblNss.Size = new System.Drawing.Size(32, 13);
            this.lblNss.Text = "NSS:";

            this.lblEspecialidad.AutoSize = true;
            this.lblEspecialidad.Location = new System.Drawing.Point(24, 153);
            this.lblEspecialidad.Name = "lblEspecialidad";
            this.lblEspecialidad.Size = new System.Drawing.Size(70, 13);
            this.lblEspecialidad.Text = "Especialidad:";

            this.tbLogin.Location = new System.Drawing.Point(115, 45);
            this.tbLogin.Name = "tbLogin";
            this.tbLogin.ReadOnly = true;
            this.tbLogin.Size = new System.Drawing.Size(220, 20);

            this.tbNombre.Location = new System.Drawing.Point(115, 80);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.ReadOnly = true;
            this.tbNombre.Size = new System.Drawing.Size(220, 20);

            this.tbNss.Location = new System.Drawing.Point(115, 115);
            this.tbNss.Name = "tbNss";
            this.tbNss.ReadOnly = true;
            this.tbNss.Size = new System.Drawing.Size(220, 20);

            this.tbEspecialidad.Location = new System.Drawing.Point(115, 150);
            this.tbEspecialidad.Name = "tbEspecialidad";
            this.tbEspecialidad.ReadOnly = true;
            this.tbEspecialidad.Size = new System.Drawing.Size(220, 20);

            this.btnCerrar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnCerrar.Location = new System.Drawing.Point(250, 192);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(85, 28);
            this.btnCerrar.Text = "Cerrar";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 240);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.tbEspecialidad);
            this.Controls.Add(this.tbNss);
            this.Controls.Add(this.tbNombre);
            this.Controls.Add(this.tbLogin);
            this.Controls.Add(this.lblEspecialidad);
            this.Controls.Add(this.lblNss);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.bnNavegador);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FRecorridoProfesores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Recorrido de Profesores";
            ((System.ComponentModel.ISupportInitialize)(this.bnNavegador)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.BindingNavigator bnNavegador;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblNss;
        private System.Windows.Forms.Label lblEspecialidad;
        private System.Windows.Forms.TextBox tbLogin;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.TextBox tbNss;
        private System.Windows.Forms.TextBox tbEspecialidad;
        private System.Windows.Forms.Button btnCerrar;
    }
}
