import os

CARPETA_PROYECTO = "."


def generar_fmatricula(carpeta):
    os.makedirs(carpeta, exist_ok=True)

    # Borrar archivos antiguos de FMatricula si existen
    for ext in [".cs", ".Designer.cs", ".resx"]:
        ruta = os.path.join(carpeta, "FMatricula" + ext)
        if os.path.exists(ruta):
            os.remove(ruta)
            print(f"Borrado antiguo: FMatricula{ext}")

    designer_code = """namespace Presentacion_windows
{
    partial class FMatricula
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
            this.lblCurso = new System.Windows.Forms.Label();
            this.cbCurso = new System.Windows.Forms.ComboBox();
            this.lblAlumno = new System.Windows.Forms.Label();
            this.cbAlumno = new System.Windows.Forms.ComboBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCurso
            // 
            this.lblCurso.AutoSize = true;
            this.lblCurso.Location = new System.Drawing.Point(24, 24);
            this.lblCurso.Name = "lblCurso";
            this.lblCurso.Size = new System.Drawing.Size(41, 15);
            this.lblCurso.TabIndex = 0;
            this.lblCurso.Text = "Curso:";
            // 
            // cbCurso
            // 
            this.cbCurso.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCurso.FormattingEnabled = true;
            this.cbCurso.Location = new System.Drawing.Point(24, 42);
            this.cbCurso.Name = "cbCurso";
            this.cbCurso.Size = new System.Drawing.Size(280, 23);
            this.cbCurso.TabIndex = 1;
            // 
            // lblAlumno
            // 
            this.lblAlumno.AutoSize = true;
            this.lblAlumno.Location = new System.Drawing.Point(24, 82);
            this.lblAlumno.Name = "lblAlumno";
            this.lblAlumno.Size = new System.Drawing.Size(52, 15);
            this.lblAlumno.TabIndex = 2;
            this.lblAlumno.Text = "Alumno:";
            // 
            // cbAlumno
            // 
            this.cbAlumno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAlumno.FormattingEnabled = true;
            this.cbAlumno.Location = new System.Drawing.Point(24, 100);
            this.cbAlumno.Name = "cbAlumno";
            this.cbAlumno.Size = new System.Drawing.Size(280, 23);
            this.cbAlumno.TabIndex = 3;
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(138, 148);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(80, 28);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(224, 148);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // FMatricula
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(330, 198);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.cbAlumno);
            this.Controls.Add(this.lblAlumno);
            this.Controls.Add(this.cbCurso);
            this.Controls.Add(this.lblCurso);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FMatricula";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Matrícula";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCurso;
        private System.Windows.Forms.ComboBox cbCurso;
        private System.Windows.Forms.Label lblAlumno;
        private System.Windows.Forms.ComboBox cbAlumno;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
"""

    cs_code = """using MD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FMatricula : Form
    {
        public Curso CursoSeleccionado => cbCurso.SelectedItem as Curso;
        public Alumno AlumnoSeleccionado => cbAlumno.SelectedItem as Alumno;

        public FMatricula()
        {
            InitializeComponent();
        }

        public FMatricula(string titulo, IEnumerable<Curso> cursos, IEnumerable<Alumno> alumnos) : this()
        {
            this.Text = titulo;
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;

            cbCurso.DisplayMember = "Titulo";
            cbCurso.DataSource = cursos.ToList();

            cbAlumno.DisplayMember = "Nombre";
            cbAlumno.DataSource = alumnos.ToList();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (CursoSeleccionado == null || AlumnoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un curso y un alumno.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
"""

    with open(os.path.join(carpeta, "FMatricula.Designer.cs"), "w", encoding="utf-8-sig") as f:
        f.write(designer_code)
    print("Creado nuevo: FMatricula.Designer.cs")

    with open(os.path.join(carpeta, "FMatricula.cs"), "w", encoding="utf-8-sig") as f:
        f.write(cs_code)
    print("Creado nuevo: FMatricula.cs")


if __name__ == "__main__":
    generar_fmatricula(CARPETA_PROYECTO)