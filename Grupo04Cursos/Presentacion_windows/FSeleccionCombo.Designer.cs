namespace Presentacion_windows
{
    partial class FSeleccionCombo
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
            this.lblClave.Location = new System.Drawing.Point(214, 143);
            this.lblClave.Name = "lblClave";
            this.lblClave.Size = new System.Drawing.Size(26, 13);
            this.lblClave.TabIndex = 0;
            this.lblClave.Text = "DNI";
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Location = new System.Drawing.Point(217, 181);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(44, 13);
            this.lblDetalle.TabIndex = 1;
            this.lblDetalle.Text = "Nombre";
            // 
            // cbClave
            // 
            this.cbClave.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClave.FormattingEnabled = true;
            this.cbClave.Location = new System.Drawing.Point(398, 143);
            this.cbClave.Name = "cbClave";
            this.cbClave.Size = new System.Drawing.Size(121, 21);
            this.cbClave.TabIndex = 2;
            this.cbClave.SelectedIndexChanged += new System.EventHandler(this.cbClave_SelectedIndexChanged);
            // 
            // tbDetalle
            // 
            this.tbDetalle.Location = new System.Drawing.Point(398, 178);
            this.tbDetalle.Name = "tbDetalle";
            this.tbDetalle.ReadOnly = true;
            this.tbDetalle.Size = new System.Drawing.Size(100, 20);
            this.tbDetalle.TabIndex = 3;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(220, 275);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(75, 23);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Seleccionar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(372, 275);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 23);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cerrar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FSeleccionCombo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.tbDetalle);
            this.Controls.Add(this.cbClave);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.lblClave);
            this.Name = "FSeleccionCombo";
            this.Text = "FSeleccionCombo";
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