using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class VueloNegocio
    {
        private VuelosDato vuelosDato;
        public VueloNegocio()
        {
            vuelosDato = new VuelosDato();
        }

        public List<VueloEntidad> ObtenerTodos()
        {
            return vuelosDato.ObtenerTodos();
        }

        public bool Agregar(VueloEntidad vuelo)
        {
            return vuelosDato.Agregar(vuelo);
        }

        public bool Eliminar(int id)
        {
            return vuelosDato.Eliminar(id);
        }

        public bool Actualizar(VueloEntidad vuelo)
        {
            return vuelosDato.Actualizar(vuelo);

        }
    }
}
