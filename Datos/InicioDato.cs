using Entidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class InicioDato
    {
        private SqlConnection conexion;
        public InicioDato() 
        {
            conexion = new Conexion().connection;
        }
        public ResultadoIniciarSesion IniciarSesion(string correo, string contrasena)
        {
            ResultadoIniciarSesion resultado = new ResultadoIniciarSesion();
            try
            {
                string consulta = "select Id, IdPuesto, Nombre, Correo, Contrasena from dbo.Empleado where correo = @correo";
                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@correo", correo);
                conexion.Open();

                SqlDataReader lector = comando.ExecuteReader();


                if (lector.Read() && lector.GetString(4) == contrasena) 
                {


                    EmpleadoEntidad empleado = new EmpleadoEntidad()
                    {
                        Id = lector.GetInt32(0),
                        IdPuesto = lector.GetInt32(1),
                        Nombre = lector.GetString(2),
                        Correo = lector.GetString(3),
                    };

                    DetalleInicioSesion.Iniciar(empleado);
                    resultado.Empleado = empleado;
                    resultado.Exito = true;
                }
                

                if(resultado.Empleado == null)
                {
                    resultado.MensajeError = "No se encontro el usuario, revisa la contraseña o el correo de usuario.";
                }

                return resultado;

            }
            catch (Exception ex)
            {
                resultado.MensajeError += ex.ToString();
                return resultado;
            }
            finally
            {
                conexion.Close();
            }
        }
    }
}
