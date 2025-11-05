using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class ClienteNegocio
    {
        private ClienteDato clienteDato;
        public ClienteNegocio()
        {
            clienteDato = new ClienteDato();
        }

        public List<DepartamentoEntidad> ObtenerDepartamentos()
        {
            return clienteDato.ObtenerDepartamentos();
        }
        public List<MunicipioEntidad> ObtenerMunicipios()
        {
            return clienteDato.ObtenerMunicipios();
        }
        public List<ClienteEntidad> ObtenerClientes()
        {
            return clienteDato.ObtenerClientes();
        }

        public List<TelefonoEntidad> ObtenerTelefonosPorCliente(int idCliente)
        {
            return clienteDato.ObtenerTelefonosPorCliente(idCliente);
        }

        public bool AgregarTelefono(TelefonoEntidad telefono)
        {
            return clienteDato.AgregarTelefono(telefono);
        }
        public bool Agregar(ClienteEntidad cliente)
        {
            return clienteDato.Agregar(cliente);
        }

        public bool Eliminar(int id)
        {
            return clienteDato.Eliminar(id);
        }

        public bool EliminarTelefono(int id)
        {
            return clienteDato.EliminarTelefono(id);
        }
        public bool Actualizar(ClienteEntidad cliente)
        {
            return clienteDato.Actualizar(cliente);
        }

        public bool ActualizarTelefono(TelefonoEntidad telefono)
        {
            return clienteDato.ActualizarTelefono(telefono);
        }
    }
}
