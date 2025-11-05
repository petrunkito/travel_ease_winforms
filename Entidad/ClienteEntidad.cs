using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class ClienteEntidad
    {
        public int Id { get; set; }
	    public int IdMunicipio { get; set; }
		public int IdEmpleado { get; set; }
		public string Nombre { get; set; }
        public string Cedula { get; set; }
        public string Direccion { get; set; }
    }
}
