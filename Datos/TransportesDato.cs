using Entidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Datos
{
    public class TransportesDato
    {
        private SqlConnection conexion;
        public TransportesDato()
        {
            conexion = new Conexion().connection;
        }

        public List<TipoTransporteEntidad> ObtenerTiposTransporte()
        {
            try
            {
                DataSet dataSet = new DataSet();
                string sql = "SELECT * FROM vista_TiposTransporteActivos";
                SqlCommand comando = new SqlCommand(sql, conexion);
                SqlDataAdapter adaptador = new SqlDataAdapter();

                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new TipoTransporteEntidad()
                {
                    Id = x.Field<int>("Id"),
                    Nombre = x.Field<string>("Nombre"),
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<TipoTransporteEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }
        public List<DetalleTransporte> ObtenerTodos()
        {

            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("SELECT * FROM vista_DetalleTransporteActivo");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new DetalleTransporte()
                {
                    Id = x.Field<int>("Id"),
                    Nombre = x.Field<string>("Nombre"),
                    Origen = x.Field<string>("Origen"),
                    Destino = x.Field<string>("Destino"),
                    Precio = x.Field<decimal>("Precio")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<DetalleTransporte>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public bool Agregar(TransporteEntidad transporte)
        {
            try
            {
                string sql = "sp_insertarTransporte";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@idTipoTransporte", transporte.IdTipoTransporte);
                command.Parameters.AddWithValue("@origen", transporte.Origen);
                command.Parameters.AddWithValue("@destino", transporte.Destino);
                command.Parameters.AddWithValue("@precio", transporte.Precio);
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
                string sql = "sp_eliminarTransporte";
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

        public bool Actualizar(TransporteEntidad transporte)
        {
            try
            {
                string sql = "sp_actualizarTransporte";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@id", transporte.Id);
                command.Parameters.AddWithValue("@idTipoTransporte", transporte.IdTipoTransporte);
                command.Parameters.AddWithValue("@origen", transporte.Origen);
                command.Parameters.AddWithValue("@destino", transporte.Destino);
                command.Parameters.AddWithValue("@precio", transporte.Precio);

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
