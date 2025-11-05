 using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class Conexion
    {
        string nombreServidor = "DESKTOP-EU1G0CC\\SQLDEV";
        string dataBase = "TravelEase";

        public SqlConnection connection;

        public Conexion()
        {
            string textConnection =
            $"Data Source={nombreServidor};Initial Catalog={dataBase};Integrated Security=True;Encrypt=False";
            connection = new SqlConnection(textConnection);
        }


    }
}
