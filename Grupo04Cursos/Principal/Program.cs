using ILN;
using LN;
using MD;
using Persistencia;
using Presentacion_windows;
using System;
using System.Windows.Forms;

namespace Principal
{
    /// <summary>
    /// Clase principal de arranque de la aplicación Windows Forms.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IPersistencia persistencia = new Persistencia.Persistencia();
            DatosPrueba.Poblar(persistencia);

            bool continuar = true;
            while (continuar)
            {
                continuar = false;
                ILNE lne = new LNE(persistencia);

                using (FLogin fLogin = new FLogin(lne))
                {
                    if (fLogin.ShowDialog() == DialogResult.OK && fLogin.empleadoAutenticado != null)
                    {
                        Empleado emp = fLogin.empleadoAutenticado;
                        FPrincipal fPrincipal = null;

                        if (emp is Gestor gestor)
                        {
                            ILNG lng = new LNG(persistencia, gestor);
                            fPrincipal = new FGestor(lng);
                        }
                        else if (emp is Profesor profesor)
                        {
                            ILNP lnp = new LNP(persistencia, profesor);
                            fPrincipal = new FProfesor(lnp);
                        }

                        if (fPrincipal != null)
                        {
                            Application.Run(fPrincipal);
                            continuar = fPrincipal.CambioUsuarioSolicitado;
                            fPrincipal.Dispose();
                        }
                    }
                }
            }
        }
    }
}