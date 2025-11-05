using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class ReservaEntidad
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public int IdPaqueteTuristico { get; set; }
        public int IdEstadoReserva { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreCliente { get; set; }
        public string NombrePaquete { get; set; }
        public decimal Total { get; set; }
        public string EstadoReserva { get; set; }
    }
}
