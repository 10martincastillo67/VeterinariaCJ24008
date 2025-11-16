using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VeterinariaApp.DB;
using VeterinariaApp.Modelos;

namespace VeterinariaApp.DAL
{
    public class ClienteDAL
    {
        // Listar todos los clientes
        public static List<Cliente> Listar()
        {
            var lista = new List<Cliente>();
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT * FROM Clientes";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Cliente
                    {
                        IdCliente = dr.GetInt32("IdCliente"),
                        Nombres = dr.GetString("Nombres"),
                        Apellidos = dr.GetString("Apellidos"),
                        Telefono = dr.GetString("Telefono"),
                        Email = dr.GetString("Email"),
                        Direccion = dr.GetString("Direccion")
                    });
                }
            }
            return lista;
        }

        // Agregar nuevo cliente
        public static int Agregar(Cliente c)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "INSERT INTO Clientes (Nombres, Apellidos, Telefono, Email, Direccion) VALUES (@n, @a, @t, @e, @d)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", c.Nombres);
                cmd.Parameters.AddWithValue("@a", c.Apellidos);
                cmd.Parameters.AddWithValue("@t", c.Telefono);
                cmd.Parameters.AddWithValue("@e", c.Email);
                cmd.Parameters.AddWithValue("@d", c.Direccion);
                return cmd.ExecuteNonQuery();
            }
        }

        // Actualizar recibe un objeto de tipo Cliente donde contiene los datos para actualziar con su respectivo id para identificar el cliente a actualziar
        public static int Actualizar(Cliente c)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE Clientes SET Nombres=@n, Apellidos=@a, Telefono=@t, Email=@e, Direccion=@d WHERE IdCliente=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", c.Nombres);
                cmd.Parameters.AddWithValue("@a", c.Apellidos);
                cmd.Parameters.AddWithValue("@t", c.Telefono);
                cmd.Parameters.AddWithValue("@e", c.Email);
                cmd.Parameters.AddWithValue("@d", c.Direccion);
                cmd.Parameters.AddWithValue("@id", c.IdCliente);
                return cmd.ExecuteNonQuery();
            }
        }

        // Eliminar recibe un id para buscar en la base y eliminarlo
        public static int Eliminar(int id)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM Clientes WHERE IdCliente=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
