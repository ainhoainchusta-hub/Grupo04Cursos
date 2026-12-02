using System;
using CapaPersistencia;
using MD;

namespace LN_P
{
    /// <summary>
    /// Lógica de negocio de profesores específica para el rol Profesor.
    /// Permite consultar la información propia del profesor autenticado.
    /// </summary>
    public class LNPP : LNEP
    {
        /// <summary>
        /// Inicializa el módulo de profesores para el rol Profesor.
        /// </summary>
        /// <param name="persistencia">Implementación de la capa de persistencia.</param>
        /// <pre>El parámetro persistencia no debe ser null.</pre>
        /// <pos>La instancia queda lista para ejecutar operaciones propias del profesor.</pos>
        public LNPP(IPersistencia persistencia) : base(persistencia)
        {
        }

        /// <summary>
        /// Obtiene la información actualizada desde persistencia del profesor autenticado.
        /// </summary>
        /// <param name="profesor">Instancia del profesor autenticado en la sesión.</param>
        /// <pre>El parámetro profesor no debe ser null y debe existir en el sistema.</pre>
        /// <pos>Devuelve el objeto Profesor actualizado correspondiente a la sesión activa.</pos>
        public Profesor ObtenerMiInformacion(Profesor profesor)
        {
            if (profesor == null)
                throw new ArgumentNullException(nameof(profesor));

            Profesor actualizado = persistencia.obtenerTrabajadorPorLogin(profesor.Login) as Profesor;
            if (actualizado == null)
                throw new InvalidOperationException("No se encontró la información del profesor autenticado.");

            return actualizado;
        }
    }
}

