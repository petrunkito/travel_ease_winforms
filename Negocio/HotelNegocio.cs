using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class HotelNegocio
    {
        private HotelDato hotelDato;
        public HotelNegocio()
        {
            hotelDato = new HotelDato();
        }

        public List<HotelEntidad> ObtenerTodos()
        {
            return hotelDato.ObtenerTodos();
        }

        public bool Agregar(HotelEntidad hotel)
        {
            return hotelDato.Agregar(hotel);
        }

        public bool Eliminar(int id)
        {
            return hotelDato.Eliminar(id);
        }

        public bool Actualizar(HotelEntidad hotel)
        {
            return hotelDato.Actualizar(hotel);

        }
    }
}
