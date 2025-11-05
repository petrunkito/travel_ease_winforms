using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class DetallePaqueteTuristicoEntidad
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public List<ServiciosPaquete> ServiciosPaquete { get; set; }
    }

    public class ServiciosPaquete
    {
        public int IdServicio { get; set; }
        public int Cantidad { get; set; }
        public string TipoServicio { get; set; }
    }
}
