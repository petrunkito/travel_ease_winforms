using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class TransporteNegocio
    {
        TransportesDato transporteDato;
        public TransporteNegocio()
        {
            transporteDato = new TransportesDato();
        }
        public bool Agregar(TransporteEntidad transporte)
        {
            return transporteDato.Agregar(transporte);
        }

        public List<TipoTransporteEntidad> ObtenerTiposTransporte()
        {
            return transporteDato.ObtenerTiposTransporte();
        }

        public List<DetalleTransporte> ObtenerTodos()
        {
            return transporteDato.ObtenerTodos();
        }

        public bool Eliminar(int id)
        {
            return transporteDato.Eliminar(id);
        }

        public bool Actualizar(TransporteEntidad transporte)
        {
            return transporteDato.Actualizar(transporte);
        }
    }
}
