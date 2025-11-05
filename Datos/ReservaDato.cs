using Entidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class ReservaDato
    {
        private SqlConnection conexion;
        public ReservaDato()
        {
            conexion = new Conexion().connection;
        }
        public List<EstadoReservaEntidad> ObtenerEstados()
        {
            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("SELECT * FROM vista_EstadosReservaActivos");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new EstadoReservaEntidad()
                {
                    Id = x.Field<int>("Id"),
                    Descripcion = x.Field<string>("Descripcion")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<EstadoReservaEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public List<ReservaEntidad> ObtenerReservas()
        {
            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("dbo.sp_ObtenerDetallesReservas");
                comando.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adaptador = new SqlDataAdapter();
                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);
                return dataSet.Tables[0].AsEnumerable().Select(x => new ReservaEntidad()
                {
                    Id = x.Field<int>("Id"),
                    IdCliente = x.Field<int>("IdCliente"),
                    IdPaqueteTuristico = x.Field<int>("IdPaqueteTuristico"),
                    IdEstadoReserva = x.Field<int>("IdEstadoReserva"),
                    Fecha = x.Field<DateTime>("Fecha"),
                    NombreCliente = x.Field<string>("NombreCliente"),
                    NombrePaquete = x.Field<string>("NombrePaquete"),
                    Total = x.Field<decimal?>("Total") ?? 0,
                    EstadoReserva = x.Field<string>("EstadoReserva")

                }).ToList();
            }
            catch (Exception ex)
            {
                return new List<ReservaEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }
              
        public bool CrearReserva(ReservaEntidad reserva)
        {
            try
            {
                List<EstadoReservaEntidad> estados = ObtenerEstados();
                if (estados.Count == 0) return false;

                EstadoReservaEntidad estado = estados.FirstOrDefault(e => e.Descripcion == "Reservado");
                if(estado == null) return false;

                int idEmpleado = DetalleInicioSesion.detalleInicioSesion.Id;
                string sql = "sp_insertarReserva";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@idCliente", reserva.IdCliente);
                command.Parameters.AddWithValue("@idPaqueteTuristico", reserva.IdPaqueteTuristico);
                command.Parameters.AddWithValue("@idEmpleado", idEmpleado);
                command.Parameters.AddWithValue("@idEstadoReserva", estado.Id);
                conexion.Open();
                int commandExecuted = command.ExecuteNonQuery();
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
            finally
            {
                conexion.Close();
            }
        }

        public bool ActualizarReserva(ReservaEntidad reserva)
        {
            try
            {
                SqlCommand comandoActualizar = new SqlCommand(
                "sp_actualizarReserva", conexion);
                comandoActualizar.CommandType = CommandType.StoredProcedure;
                comandoActualizar.Parameters.AddWithValue("@idCliente", reserva.IdCliente);
                comandoActualizar.Parameters.AddWithValue("@idPaqueteTuristico", reserva.IdPaqueteTuristico);
                comandoActualizar.Parameters.AddWithValue("@idEstadoReserva", reserva.IdEstadoReserva);
                comandoActualizar.Parameters.AddWithValue("@id", reserva.Id);
                conexion.Open();
                int filasAfectadas = comandoActualizar.ExecuteNonQuery();
                if (filasAfectadas == 0) return false;
                return true;
            }
            catch (Exception ex)
            {
                return false; // Error al ejecutar la actualización
            }
            finally
            {
                conexion.Close();
            }
        }
    }
}
