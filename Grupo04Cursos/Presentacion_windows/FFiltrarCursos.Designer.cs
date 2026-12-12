namespace Presentacion_windows
{
    partial class FFiltrarCursos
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
            this.chkSoloHabilitados = new System.Windows.Forms.CheckBox();
            this.chkPrecioMax = new System.Windows.Forms.CheckBox();
            this.tbPrecioMax = new System.Windows.Forms.TextBox();
            this.chkHorasMin = new System.Windows.Forms.CheckBox();
            this.tbHorasMin = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // chkSoloHabilitados
            // 
            this.chkSoloHabilitados.AutoSize = true;
            this.chkSoloHabilitados.Location = new System.Drawing.Point(22, 22);
            this.chkSoloHabilitados.Name = "chkSoloHabilitados";
            this.chkSoloHabilitados.Size = new System.Drawing.Size(147, 19);
            this.chkSoloHabilitados.TabIndex = 0;
            this.chkSoloHabilitados.Text = "Solo cursos habilitados";
            this.chkSoloHabilitados.UseVisualStyleBackColor = true;
            // 
            // chkPrecioMax
            // 
            this.chkPrecioMax.AutoSize = true;
            this.chkPrecioMax.Location = new System.Drawing.Point(22, 58);
            this.chkPrecioMax.Name = "chkPrecioMax";
            this.chkPrecioMax.Size = new System.Drawing.Size(128, 19);
            this.chkPrecioMax.TabIndex = 1;
            this.chkPrecioMax.Text = "Precio máximo (€):";
            this.chkPrecioMax.UseVisualStyleBackColor = true;
            // 
            // tbPrecioMax
            // 
            this.tbPrecioMax.Location = new System.Drawing.Point(175, 55);
            this.tbPrecioMax.Name = "tbPrecioMax";
            this.tbPrecioMax.Size = new System.Drawing.Size(120, 23);
            this.tbPrecioMax.TabIndex = 2;
            // 
            // chkHorasMin
            // 
            this.chkHorasMin.AutoSize = true;
            this.chkHorasMin.Location = new System.Drawing.Point(22, 95);
            this.chkHorasMin.Name = "chkHorasMin";
            this.chkHorasMin.Size = new System.Drawing.Size(107, 19);
            this.chkHorasMin.TabIndex = 3;
            this.chkHorasMin.Text = "Horas mínimas:";
            this.chkHorasMin.UseVisualStyleBackColor = true;
            // 
            // tbHorasMin
            // 
            this.tbHorasMin.Location = new System.Drawing.Point(175, 92);
            this.tbHorasMin.Name = "tbHorasMin";
            this.tbHorasMin.Size = new System.Drawing.Size(120, 23);
            this.tbHorasMin.TabIndex = 4;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(129, 138);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(80, 28);
            this.btnAceptar.TabIndex = 5;
            this.btnAceptar.Text = "Filtrar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(215, 138);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FFiltrarCursos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(318, 185);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.tbHorasMin);
            this.Controls.Add(this.chkHorasMin);
            this.Controls.Add(this.tbPrecioMax);
            this.Controls.Add(this.chkPrecioMax);
            this.Controls.Add(this.chkSoloHabilitados);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FFiltrarCursos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Filtrar cursos";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.CheckBox chkSoloHabilitados;
        private System.Windows.Forms.CheckBox chkPrecioMax;
        private System.Windows.Forms.TextBox tbPrecioMax;
        private System.Windows.Forms.CheckBox chkHorasMin;
        private System.Windows.Forms.TextBox tbHorasMin;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
