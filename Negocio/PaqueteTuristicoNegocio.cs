using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class PaqueteTuristicoNegocio
    {
        private PaqueteTuristicoDato paqueteTuristicoDato;
        public PaqueteTuristicoNegocio()
        {
            paqueteTuristicoDato = new PaqueteTuristicoDato();
        }
        public List<PaqueteTuristicoEntidad> ObtenerPaquetesTuristicos()
        {
            return paqueteTuristicoDato.ObtenerPaquetesTuristicos();
        }

        public List<ServiciosIncluyePaqueteEntidad> ObtenerServiciosPorPaquete(int idPaqueteTuristico)
        {
            return paqueteTuristicoDato.ObtenerServiciosPorPaquete(idPaqueteTuristico);
        }

        public bool CrearPaqueteTuristico(DetallePaqueteTuristicoEntidad detallePaquete)
        {
            return paqueteTuristicoDato.CrearPaqueteTuristico(detallePaquete);
        }

        public bool Eliminar(int id)
        {
            return paqueteTuristicoDato.Eliminar(id);
        }

        public bool Actualizar(DetallePaqueteTuristicoEntidad detallePaquete)
        {
            return paqueteTuristicoDato.Actualizar(detallePaquete);
        }
    }
}
