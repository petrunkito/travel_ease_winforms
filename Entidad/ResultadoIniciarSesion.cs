using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class ResultadoIniciarSesion
    {
        public bool Exito { get; set; } = false;
        public EmpleadoEntidad Empleado { get; set; }
        public string MensajeError { get; set; }
    }
}
