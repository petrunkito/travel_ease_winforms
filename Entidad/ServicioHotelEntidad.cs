using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class ServicioHotelEntidad
    {
        public int Id { get; set; }
        public int IdHotel { get; set; }    
        public int IdPaqueteTuristico { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }
}
