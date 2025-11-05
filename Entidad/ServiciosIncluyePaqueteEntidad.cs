using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class ServiciosIncluyePaqueteEntidad
    {
        public int IdPaqueteTuristico { get; set; }  
        public int IdServicio { get; set; }
        public string Detalle { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public string TipoServicio { get; set; }
        public bool EsNuevo { get; set; } = false;
    }
}
