using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using Entidad;

namespace Datos
{
    public class VuelosDato
    {
        private SqlConnection conexion;
        public VuelosDato()
        {
            conexion = new Conexion().connection;
        }
        public List<VueloEntidad> ObtenerTodos()
        {

            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("SELECT * FROM vista_VuelosActivos");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new VueloEntidad()
                {
                    Id = x.Field<int>("Id"),
                    AeroLinea = x.Field<string>("Aerolinea"),
                    Origen = x.Field<string>("Origen"),
                    Destino = x.Field<string>("Destino"),
                    FechaSalida = x.Field<DateTime>("FechaSalida"),
                    FechaEntrada = x.Field<DateTime>("FechaEntrada"),
                    Precio = x.Field<decimal>("Precio")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<VueloEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public bool Agregar(VueloEntidad vuelo)
        {
            try
            {
                string sql = "sp_insertarVuelo";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@aerolinea", vuelo.AeroLinea);
                command.Parameters.AddWithValue("@origen", vuelo.Origen);
                command.Parameters.AddWithValue("@destino", vuelo.Destino);
                command.Parameters.AddWithValue("@fechasalida", vuelo.FechaSalida.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@fechaentrada", vuelo.FechaEntrada.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@precio", vuelo.Precio);
                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }finally
            {
                conexion.Close();
            }

        }
        public bool Eliminar(int id)
        {
            try
            {
                string sql = "sp_desactivarVuelo";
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
            }finally
            {
                conexion.Close();
            }
        }

        public bool Actualizar(VueloEntidad vuelo)
        {
            try
            {
                string sql = "sp_actualizarVuelo";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@id", vuelo.Id);
                command.Parameters.AddWithValue("@aerolinea", vuelo.AeroLinea);
                command.Parameters.AddWithValue("@origen", vuelo.Origen);
                command.Parameters.AddWithValue("@destino", vuelo.Destino);
                command.Parameters.AddWithValue("@fechasalida", vuelo.FechaSalida.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@fechaentrada", vuelo.FechaEntrada.ToString("yyyy-MM-dd HH:mm:ss"));
                command.Parameters.AddWithValue("@precio", vuelo.Precio);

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
