using Datos;
using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class InicioNegocio
    {
        public InicioNegocio()
        {

        }

        public ResultadoIniciarSesion IniciarSesion(string correo, string contrasena)
        {
            ResultadoIniciarSesion resultado = new ResultadoIniciarSesion();
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
            {
                resultado.MensajeError = "El correo o contraseña no pueden estar vacios.";
                return resultado;
            }

            InicioDato inicioDato = new InicioDato(); ;
            return inicioDato.IniciarSesion(correo, contrasena);
        }
    }
}
