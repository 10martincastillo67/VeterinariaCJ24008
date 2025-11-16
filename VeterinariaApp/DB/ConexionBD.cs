using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinariaApp.DB
{
    public  class ConexionBD
    {
        public static MySqlConnection ObtenerConexion()
        {
            string servidor = "localhost";
            string bd = "veterinariadb";
            string usuario = "root";
            string password = "root";
            string cadenaConexion = $"server={servidor};database={bd};uid={usuario};pwd={password};";

            MySqlConnection conexion = new MySqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }

    }
}
