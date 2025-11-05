using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class DetalleInicioSesion
    {
        public static EmpleadoEntidad detalleInicioSesion { get; private set; }
        public static void Iniciar(EmpleadoEntidad empledo)
        {
            if(detalleInicioSesion == null)
            {
                detalleInicioSesion = empledo;
            }

        }
        private DetalleInicioSesion() { }
    }
}
