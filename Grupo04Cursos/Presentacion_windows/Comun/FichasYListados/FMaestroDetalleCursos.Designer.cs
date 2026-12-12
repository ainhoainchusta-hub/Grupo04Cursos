namespace Presentacion_windows
{
    partial class FMaestroDetalleCursos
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
            this.btnOrdCodigo = new System.Windows.Forms.Button();
            this.btnOrdTitulo = new System.Windows.Forms.Button();
            this.btnOrdHoras = new System.Windows.Forms.Button();
            this.btnOrdPrecio = new System.Windows.Forms.Button();
            this.dgvCursos = new System.Windows.Forms.DataGridView();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOrdCodigo
            // 
            this.btnOrdCodigo.Location = new System.Drawing.Point(16, 15);
            this.btnOrdCodigo.Name = "btnOrdCodigo";
            this.btnOrdCodigo.Size = new System.Drawing.Size(145, 28);
            this.btnOrdCodigo.TabIndex = 0;
            this.btnOrdCodigo.Text = "Ordenar por Código";
            this.btnOrdCodigo.UseVisualStyleBackColor = true;
            this.btnOrdCodigo.Click += new System.EventHandler(this.btnOrdCodigo_Click);
            // 
            // btnOrdTitulo
            // 
            this.btnOrdTitulo.Location = new System.Drawing.Point(170, 15);
            this.btnOrdTitulo.Name = "btnOrdTitulo";
            this.btnOrdTitulo.Size = new System.Drawing.Size(145, 28);
            this.btnOrdTitulo.TabIndex = 1;
            this.btnOrdTitulo.Text = "Ordenar por Título";
            this.btnOrdTitulo.UseVisualStyleBackColor = true;
            this.btnOrdTitulo.Click += new System.EventHandler(this.btnOrdTitulo_Click);
            // 
            // btnOrdHoras
            // 
            this.btnOrdHoras.Location = new System.Drawing.Point(324, 15);
            this.btnOrdHoras.Name = "btnOrdHoras";
            this.btnOrdHoras.Size = new System.Drawing.Size(145, 28);
            this.btnOrdHoras.TabIndex = 2;
            this.btnOrdHoras.Text = "Ordenar por Horas";
            this.btnOrdHoras.UseVisualStyleBackColor = true;
            this.btnOrdHoras.Click += new System.EventHandler(this.btnOrdHoras_Click);
            // 
            // btnOrdPrecio
            // 
            this.btnOrdPrecio.Location = new System.Drawing.Point(478, 15);
            this.btnOrdPrecio.Name = "btnOrdPrecio";
            this.btnOrdPrecio.Size = new System.Drawing.Size(145, 28);
            this.btnOrdPrecio.TabIndex = 3;
            this.btnOrdPrecio.Text = "Ordenar por Precio";
            this.btnOrdPrecio.UseVisualStyleBackColor = true;
            this.btnOrdPrecio.Click += new System.EventHandler(this.btnOrdPrecio_Click);
            // 
            // dgvCursos
            // 
            this.dgvCursos.AllowUserToAddRows = false;
            this.dgvCursos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCursos.Location = new System.Drawing.Point(16, 55);
            this.dgvCursos.MultiSelect = false;
            this.dgvCursos.Name = "dgvCursos";
            this.dgvCursos.ReadOnly = true;
            this.dgvCursos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCursos.Size = new System.Drawing.Size(748, 185);
            this.dgvCursos.TabIndex = 4;
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.AllowUserToAddRows = false;
            this.dgvDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalle.Location = new System.Drawing.Point(16, 252);
            this.dgvDetalle.MultiSelect = false;
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.ReadOnly = true;
            this.dgvDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalle.Size = new System.Drawing.Size(748, 185);
            this.dgvDetalle.TabIndex = 5;
            // 
            // FMaestroDetalleCursos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 455);
            this.Controls.Add(this.dgvDetalle);
            this.Controls.Add(this.dgvCursos);
            this.Controls.Add(this.btnOrdPrecio);
            this.Controls.Add(this.btnOrdHoras);
            this.Controls.Add(this.btnOrdTitulo);
            this.Controls.Add(this.btnOrdCodigo);
            this.Name = "FMaestroDetalleCursos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Listado de Cursos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCursos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnOrdCodigo;
        private System.Windows.Forms.Button btnOrdTitulo;
        private System.Windows.Forms.Button btnOrdHoras;
        private System.Windows.Forms.Button btnOrdPrecio;
        private System.Windows.Forms.DataGridView dgvCursos;
        private System.Windows.Forms.DataGridView dgvDetalle;
    }
}
