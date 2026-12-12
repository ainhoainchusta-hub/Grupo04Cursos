using LN;
using MD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion_windows
{
    public partial class FLogin : Form
    {
        private LNE ln;
        private Empleado empleadoA;
        public FLogin()
        {
            InitializeComponent();
            this.Text = "Loguearse";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.textBox1.Text))
            {
                MessageBox.Show("Debe introducir el login.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(this.textBox2.Text))
            {
                MessageBox.Show("Debe introducir la contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.textBox2.Focus();
                return;
            }

            try
            {
                empleadoA = ln.autenticar(textBox1.Text, textBox2.Text);
                if (radioButton1.Checked && empleadoA is Gestor)
                {
                    FGestor formulario = new FGestor((LNG)ln);
                    this.Hide();
                    formulario.ShowDialog();
                    this.Show();
                } else if (radioButton2.Checked && empleadoA is Profesor)
                {
                    FProfesor formulario = new FProfesor((LNP)ln);
                    this.Hide();
                    formulario.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("El usuario no corresponde con el tipo seleccionado.",
                        "Error de autenticación",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            } catch (InvalidOperationException ex) {
                MessageBox.Show(ex.Message, "Error de autenticación");
            }
        }

        public Empleado empleadoAutenticado
        {
            get
            {
                return (this.empleadoA);
            }
        }
    }
}