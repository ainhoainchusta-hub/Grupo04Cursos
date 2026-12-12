namespace Presentacion_windows
{
    partial class FSeleccionCombo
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
            this.lblClave = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.cbClave = new System.Windows.Forms.ComboBox();
            this.tbDetalle = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblClave
            // 
            this.lblClave.AutoSize = true;
            this.lblClave.Location = new System.Drawing.Point(24, 27);
            this.lblClave.Name = "lblClave";
            this.lblClave.Size = new System.Drawing.Size(29, 13);
            this.lblClave.TabIndex = 0;
            this.lblClave.Text = "DNI:";
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Location = new System.Drawing.Point(24, 62);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(47, 13);
            this.lblDetalle.TabIndex = 1;
            this.lblDetalle.Text = "Nombre:";
            // 
            // cbClave
            // 
            this.cbClave.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClave.FormattingEnabled = true;
            this.cbClave.Location = new System.Drawing.Point(95, 24);
            this.cbClave.Name = "cbClave";
            this.cbClave.Size = new System.Drawing.Size(260, 21);
            this.cbClave.TabIndex = 2;
            this.cbClave.SelectedIndexChanged += new System.EventHandler(this.cbClave_SelectedIndexChanged);
            // 
            // tbDetalle
            // 
            this.tbDetalle.Location = new System.Drawing.Point(95, 59);
            this.tbDetalle.Name = "tbDetalle";
            this.tbDetalle.ReadOnly = true;
            this.tbDetalle.Size = new System.Drawing.Size(260, 20);
            this.tbDetalle.TabIndex = 3;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(175, 102);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(85, 28);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Seleccionar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(270, 102);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 28);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cerrar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FSeleccionCombo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 150);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.tbDetalle);
            this.Controls.Add(this.cbClave);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.lblClave);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FSeleccionCombo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Selección";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.ComboBox cbClave;
        private System.Windows.Forms.TextBox tbDetalle;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
