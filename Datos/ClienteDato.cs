using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class ClienteDato
    {
        private SqlConnection conexion;
        public ClienteDato() 
        {
            conexion = new Conexion().connection;
        }

        public List<ClienteEntidad> ObtenerClientes()
        {
            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("select * from dbo.v_ObtenerClientes");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new ClienteEntidad()
                {
                    Id = x.Field<int>("Id"),
                    IdEmpleado = x.Field<int>("IdEmpleado"),
                    IdMunicipio = x.Field<int>("IdMunicipio"),
                    Nombre = x.Field<string>("Nombre"),
                    Direccion = x.Field<string>("Direccion"),
                    Cedula = x.Field<string>("Cedula")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<ClienteEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public List<DepartamentoEntidad> ObtenerDepartamentos()
        {
            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("select * from v_ObtenerDepartamentos");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new DepartamentoEntidad()
                {
                    Id = x.Field<int>("Id"),
                    Nombre = x.Field<string>("Nombre")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<DepartamentoEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public List<MunicipioEntidad> ObtenerMunicipios()
        {
            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("select * from v_ObtenerMunicipios");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new MunicipioEntidad()
                {
                    Id = x.Field<int>("Id"),
                    IdDepartamento = x.Field<int>("IdDepartamento"),
                    Nombre = x.Field<string>("Nombre")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<MunicipioEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public List<TelefonoEntidad> ObtenerTelefonosPorCliente(int idCliente)
        {
            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("select * from ObtenerTelefonosPorCliente(@idCliente)");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Parameters.AddWithValue("@idCliente", idCliente);

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new TelefonoEntidad()
                {
                    Id = x.Field<int>("Id"),
                    IdCliente = x.Field<int>("IdCliente"),
                    Numero = x.Field<string>("Numero")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<TelefonoEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }
        public bool AgregarTelefono(TelefonoEntidad telefono)
        {
            try
            {
                string sql = "sp_insertarTelefonoCliente";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@idCliente", telefono.IdCliente);
                command.Parameters.AddWithValue("@numero", telefono.Numero);
                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }
        }
        public bool Agregar(ClienteEntidad cliente)
        {
            try
            {
                int idEmpleado = DetalleInicioSesion.detalleInicioSesion.Id;
                string sql = "sp_insertarCliente";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@idMunicipio", cliente.IdMunicipio);
                command.Parameters.AddWithValue("@idEmpleado", idEmpleado);
                command.Parameters.AddWithValue("@nombre", cliente.Nombre);
                command.Parameters.AddWithValue("@cedula", cliente.Cedula);
                command.Parameters.AddWithValue("@direccion", cliente.Direccion);
                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }

        }
        public bool EliminarTelefono(int idTelefono)
        {
            try
            {
                string sql = "dbo.sp_eliminarTelefonoCliente";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@id", idTelefono);
                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }
        }
        public bool Eliminar(int id)
        {
            try
            {
                string sql = "sp_eliminarCliente";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@id", id);
                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }
        }
        public bool Actualizar(ClienteEntidad cliente)
        {
            try
            {
                string sql = "sp_actualizarCliente";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@id", cliente.Id);
                command.Parameters.AddWithValue("@idMunicipio", cliente.IdMunicipio);
                command.Parameters.AddWithValue("@nombre", cliente.Nombre);
                command.Parameters.AddWithValue("@cedula", cliente.Cedula);
                command.Parameters.AddWithValue("@direccion", cliente.Direccion);
       
                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }
        }
        public bool ActualizarTelefono(TelefonoEntidad telefono)
        {
            try
            {
                string sql = "sp_actualizarTelefonoCliente";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@id", telefono.Id);
                command.Parameters.AddWithValue("@numero", telefono.Numero);

                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }
        }

    }
}
