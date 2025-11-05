using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ReservaNegocio
    {
        private ReservaDato reservaDato;
        public ReservaNegocio()
        {
            reservaDato = new ReservaDato();
        }
        public List<EstadoReservaEntidad> ObtenerEstadosReserva()
        {
            return reservaDato.ObtenerEstados();
        }

        public List<ReservaEntidad> ObtenerReservas()
        {
            return reservaDato.ObtenerReservas();
        }

        public bool CrearReserva(ReservaEntidad reserva)
        {
            return reservaDato.CrearReserva(reserva);
        }
        public bool ActualizarReserva(ReservaEntidad reserva)
        {
            return reservaDato.ActualizarReserva(reserva);
        }
    }
}
