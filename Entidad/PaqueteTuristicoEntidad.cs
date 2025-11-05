using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class PaqueteTuristicoEntidad
    {
        public int Id { get; set; }
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal? Total { get; set; }
        public DateTime Fecha { get; set; }
    }
}
