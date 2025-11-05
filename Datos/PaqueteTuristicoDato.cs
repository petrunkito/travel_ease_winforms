using Entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class PaqueteTuristicoDato
    {
        private SqlConnection conexion;
        public PaqueteTuristicoDato()
        {
            conexion = new Conexion().connection;
        }

        public List<PaqueteTuristicoEntidad> ObtenerPaquetesTuristicos()
        {
            try
            {
                DataSet dataSet = new DataSet();
                SqlCommand comando = new SqlCommand("SELECT * FROM vista_PaquetesTuristicosActivos");
                SqlDataAdapter adaptador = new SqlDataAdapter();

                comando.Connection = conexion;
                adaptador.SelectCommand = comando;
                conexion.Open();
                adaptador.Fill(dataSet);

                return dataSet.Tables[0].AsEnumerable().Select(x => new PaqueteTuristicoEntidad()
                {
                    Id = x.Field<int>("Id"),
                    IdEmpleado = x.Field<int>("IdEmpleado"),
                    Nombre = x.Field<string>("Nombre"),
                    Descripcion = x.Field<string>("Descripcion"),
                    Total = x.Field<decimal?>("Total"),
                    Fecha = x.Field<DateTime>("Fecha")
                }).ToList();

            }
            catch (Exception ex)
            {
                return new List<PaqueteTuristicoEntidad>();
            }
            finally
            {
                conexion.Close();
            }
        }

        public List<ServiciosIncluyePaqueteEntidad> ObtenerServiciosPorPaquete(int idPaqueteTuristico)
        {
            try
            {
                SqlCommand comando = new SqlCommand("dbo.sp_ObtenerServiciosPorPaquete", conexion);
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@idPaqueteTuristico", idPaqueteTuristico);

                conexion.Open();
                SqlDataReader lector = comando.ExecuteReader();

                List<ServiciosIncluyePaqueteEntidad> servicios = new List<ServiciosIncluyePaqueteEntidad>();
                while (lector.Read())
                {

                    ServiciosIncluyePaqueteEntidad servicio = new ServiciosIncluyePaqueteEntidad()
                    {

                        IdPaqueteTuristico = lector.GetInt32(0),
                        IdServicio = lector.GetInt32(1),
                        Detalle = lector.GetString(2),
                        Precio = lector.GetDecimal(3),
                        Cantidad = lector.GetInt32(4),
                        Total = lector.GetDecimal(5),
                        TipoServicio = lector.GetString(6)

                    };
                    servicios.Add(servicio);
                }

                return servicios;
            }
            catch (Exception e)
            {
                return new List<ServiciosIncluyePaqueteEntidad>();
            }
            finally
            {
                conexion.Close();
            }

        }

        public bool CrearPaqueteTuristico(DetallePaqueteTuristicoEntidad detallePaquete)
        {
            try
            {
                List<ServiciosPaquete> servicios = detallePaquete.ServiciosPaquete;
                string idVuelos = string.Join(",", servicios.Where(x => x.TipoServicio == "Vuelo").Select(x => x.IdServicio).ToList());
                string idHoteles = string.Join(",", servicios.Where(x => x.TipoServicio == "Hotel").Select(x => x.IdServicio).ToList());
                string idTransportes = string.Join(",", servicios.Where(x => x.TipoServicio == "Transporte").Select(x => x.IdServicio).ToList());

                int idEmpleado = DetalleInicioSesion.detalleInicioSesion.Id;

                SqlCommand comandoCrearPaquete = new SqlCommand(
                    @"insert into dbo.PaqueteTuristico (idEmpleado, nombre, descripcion, fecha) 
                    values (@idEmpleado, @nombre, @descripcion, GETDATE()) SELECT CAST(SCOPE_IDENTITY() AS INT)", conexion);
                comandoCrearPaquete.Parameters.AddWithValue("@idEmpleado", idEmpleado);
                comandoCrearPaquete.Parameters.AddWithValue("@nombre", detallePaquete.Titulo);
                comandoCrearPaquete.Parameters.AddWithValue("@descripcion", detallePaquete.Descripcion);
                conexion.Open();
                object resultado = comandoCrearPaquete.ExecuteScalar();
                if (resultado == null && resultado == DBNull.Value) return false;
                conexion.Close();

                int idPaqueteTuristico = Convert.ToInt32(resultado);

                List<ServicioVueloEntidad> serviciosVuelosEntidad = new List<ServicioVueloEntidad>();
                decimal totalVuelos = 0;
                if (!string.IsNullOrEmpty(idVuelos))
                {
                    SqlDataAdapter adaptador = new SqlDataAdapter();
                    DataSet dataSet = new DataSet();

                    SqlCommand comandoTotalVuelos = new SqlCommand($"select id,precio from dbo.Vuelo  where Id in ({idVuelos})", conexion);
                    adaptador.SelectCommand = comandoTotalVuelos;
                    conexion.Open();
                    adaptador.Fill(dataSet);

                    var preciosVuelo = dataSet.Tables[0].AsEnumerable().Select(x => new
                    {
                        Id = x.Field<int>("Id"),
                        Precio = x.Field<decimal>("Precio")
                    }).ToList();

                    List<ServiciosPaquete> vuelos = servicios.Where(x => x.TipoServicio == "Vuelo").ToList();
                    foreach (ServiciosPaquete vuelo in vuelos)
                    {
                        var precioVuelo = preciosVuelo.FirstOrDefault(x => x.Id == vuelo.IdServicio);
                        if (precioVuelo == null) continue;

                        serviciosVuelosEntidad.Add(new ServicioVueloEntidad()
                        {
                            IdVuelo = vuelo.IdServicio,
                            IdPaqueteTuristico = idPaqueteTuristico,
                            Cantidad = vuelo.Cantidad,
                            Total = vuelo.Cantidad * precioVuelo.Precio
                        });

                        totalVuelos += vuelo.Cantidad * precioVuelo.Precio;
                    }
                    conexion.Close();

                }

                List<ServicioHotelEntidad> serviciosHotelesEntidad = new List<ServicioHotelEntidad>();
                decimal totalHoteles = 0;
                if (!string.IsNullOrEmpty(idHoteles))
                {
                    SqlDataAdapter adaptador = new SqlDataAdapter();
                    DataSet dataSet = new DataSet();

                    SqlCommand comandoTotalHoteles = new SqlCommand($"select id,precio from dbo.Hotel  where Id in ({idHoteles})", conexion);
                    adaptador.SelectCommand = comandoTotalHoteles;
                    conexion.Open();
                    adaptador.Fill(dataSet);

                    var preciosHotel = dataSet.Tables[0].AsEnumerable().Select(x => new
                    {
                        Id = x.Field<int>("Id"),
                        Precio = x.Field<decimal>("Precio")
                    }).ToList();

                    List<ServiciosPaquete> hoteles = servicios.Where(x => x.TipoServicio == "Hotel").ToList();
                    foreach (ServiciosPaquete hotel in hoteles)
                    {
                        var precioHotel = preciosHotel.FirstOrDefault(x => x.Id == hotel.IdServicio);
                        if (precioHotel == null) continue;
                        serviciosHotelesEntidad.Add(new ServicioHotelEntidad()
                        {
                            IdHotel = hotel.IdServicio,
                            IdPaqueteTuristico = idPaqueteTuristico,
                            Cantidad = hotel.Cantidad,
                            Total = hotel.Cantidad * precioHotel.Precio
                        });

                        totalHoteles += hotel.Cantidad * precioHotel.Precio;
                    }
                    conexion.Close();
                }

                List<ServicioTransporteEntidad> serviciosTransporteEntidad = new List<ServicioTransporteEntidad>();
                decimal totalTransportes = 0;
                if (!string.IsNullOrEmpty(idTransportes))
                {
                    SqlDataAdapter adaptador = new SqlDataAdapter();
                    DataSet dataSet = new DataSet();

                    SqlCommand comandoTotalTransportes = new SqlCommand($"select id,precio from dbo.Transporte where Id in ({idTransportes})", conexion);
                    adaptador.SelectCommand = comandoTotalTransportes;
                    conexion.Open();
                    adaptador.Fill(dataSet);

                    var preciosTransporte = dataSet.Tables[0].AsEnumerable().Select(x => new
                    {
                        Id = x.Field<int>("Id"),
                        Precio = x.Field<decimal>("Precio")
                    }).ToList();

                    List<ServiciosPaquete> transportes = servicios.Where(x => x.TipoServicio == "Transporte").ToList();
                    foreach (ServiciosPaquete transporte in transportes)
                    {
                        var precioTransporte = preciosTransporte.FirstOrDefault(x => x.Id == transporte.IdServicio);
                        if (precioTransporte == null) continue;

                        serviciosTransporteEntidad.Add(new ServicioTransporteEntidad()
                        {
                            IdTransporte = transporte.IdServicio,
                            IdPaqueteTuristico = idPaqueteTuristico,
                            Cantidad = transporte.Cantidad,
                            Total = transporte.Cantidad * precioTransporte.Precio
                        });

                        totalTransportes += transporte.Cantidad * precioTransporte.Precio;
                    }
                    conexion.Close();
                }

                decimal totalValorPaquete = totalVuelos + totalHoteles + totalTransportes;


                conexion.Open();
                foreach (ServicioVueloEntidad servicio in serviciosVuelosEntidad)
                {
                    SqlCommand comandoCrearServicioVuelo = new SqlCommand(
                        @"insert into dbo.ServicioVuelo (idVuelo, idPaqueteTuristico, Cantidad, Total) 
                        values (@idVuelo, @idPaqueteTuristico, @cantidad, @total)", conexion);
                    comandoCrearServicioVuelo.Parameters.AddWithValue("@idVuelo", servicio.IdVuelo);
                    comandoCrearServicioVuelo.Parameters.AddWithValue("@idPaqueteTuristico", idPaqueteTuristico);
                    comandoCrearServicioVuelo.Parameters.AddWithValue("@cantidad", servicio.Cantidad);
                    comandoCrearServicioVuelo.Parameters.AddWithValue("@total", servicio.Total);
                    comandoCrearServicioVuelo.ExecuteNonQuery();
                }
                conexion.Close();

                conexion.Open();
                foreach (ServicioHotelEntidad servicio in serviciosHotelesEntidad)
                {
                    SqlCommand comandoCrearServicioHotel = new SqlCommand(
                        @"insert into dbo.ServicioHotel (idHotel, idPaqueteTuristico, Cantidad, Total) 
                        values (@idHotel, @idPaqueteTuristico, @cantidad, @total)", conexion);
                    comandoCrearServicioHotel.Parameters.AddWithValue("@idHotel", servicio.IdHotel);
                    comandoCrearServicioHotel.Parameters.AddWithValue("@idPaqueteTuristico", idPaqueteTuristico);
                    comandoCrearServicioHotel.Parameters.AddWithValue("@cantidad", servicio.Cantidad);
                    comandoCrearServicioHotel.Parameters.AddWithValue("@total", servicio.Total);
                    comandoCrearServicioHotel.ExecuteNonQuery();
                }
                conexion.Close();

                conexion.Open();
                foreach (ServicioTransporteEntidad servicio in serviciosTransporteEntidad)
                {
                    SqlCommand comandoCrearServicioTransporte = new SqlCommand(
                        @"insert into dbo.ServicioTransporte (idTransporte, idPaqueteTuristico, Cantidad, Total) 
                        values (@idTransporte, @idPaqueteTuristico, @cantidad, @total)", conexion);
                    comandoCrearServicioTransporte.Parameters.AddWithValue("@idTransporte", servicio.IdTransporte);
                    comandoCrearServicioTransporte.Parameters.AddWithValue("@idPaqueteTuristico", idPaqueteTuristico);
                    comandoCrearServicioTransporte.Parameters.AddWithValue("@cantidad", servicio.Cantidad);
                    comandoCrearServicioTransporte.Parameters.AddWithValue("@total", servicio.Total);
                    comandoCrearServicioTransporte.ExecuteNonQuery();
                }
                conexion.Close();

                string sql = "update dbo.PaqueteTuristico set total = @total where Id = @id";
                SqlCommand comandoActualizarTotalPaquete = new SqlCommand(sql, conexion);
                comandoActualizarTotalPaquete.Parameters.AddWithValue("@id", idPaqueteTuristico);
                comandoActualizarTotalPaquete.Parameters.AddWithValue("@total", totalValorPaquete);

                conexion.Open();
                int commandExecuted = comandoActualizarTotalPaquete.ExecuteNonQuery();
                conexion.Close();
                return true;

            }
            catch (Exception e)
            {
                return false;
            }
            finally
            {
                if (conexion.State == ConnectionState.Open)
                    conexion.Close();
            }
        }

        public bool Eliminar(int id)
        {
            try
            {
                string sql = "sp_eliminarPaqueteTuristico";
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

        public bool Actualizar(DetallePaqueteTuristicoEntidad detallePaquete)
        {
            try
            {
                string sql = "sp_actualizarPaqueteTuristico";
                SqlCommand command = new SqlCommand(sql, conexion);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@id", detallePaquete.Id);
                command.Parameters.AddWithValue("@nombre", detallePaquete.Titulo);
                command.Parameters.AddWithValue("@descripcion", detallePaquete.Descripcion);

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
