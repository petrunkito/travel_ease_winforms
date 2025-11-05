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
    public class HotelDato
    {
        private SqlConnection conexion;
        public HotelDato()
        {
            conexion = new Conexion().connection;
        }
        public List<HotelEntidad> ObtenerTodos()
        {

            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("select * from vista_HotelesActivos");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new HotelEntidad()
                {
                    Id = x.Field<int>("Id"),
                    Nombre = x.Field<string>("Nombre"),
                    Ciudad = x.Field<string>("Ciudad"),
                    Estrellas = x.Field<int>("Estrellas"),
                    Precio = x.Field<decimal>("Precio"),
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<HotelEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public bool Agregar(HotelEntidad hotel)
        {
            try
            {
                string sql = "sp_insertarHotel";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@nombre", hotel.Nombre);
                command.Parameters.AddWithValue("@ciudad", hotel.Ciudad);
                command.Parameters.AddWithValue("@estrellas", hotel.Estrellas);
                command.Parameters.AddWithValue("@precio", hotel.Precio);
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
                string sql = "sp_eliminarHotel";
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

        public bool Actualizar(HotelEntidad hotel)
        {
            try
            {
                string sql = "sp_actualizarHoteld";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@id", hotel.Id);
                command.Parameters.AddWithValue("@nombre", hotel.Nombre);
                command.Parameters.AddWithValue("@ciudad", hotel.Ciudad);
                command.Parameters.AddWithValue("@estrellas", hotel.Estrellas);
                command.Parameters.AddWithValue("@precio", hotel.Precio);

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
