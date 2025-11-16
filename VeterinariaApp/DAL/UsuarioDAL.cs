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
    public class UsuarioDAL
    {
        // Método para listar usuarios
        public static List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT * FROM Usuarios";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Usuario
                    {
                        IdUsuario = dr.GetInt32("IdUsuario"),
                        NombreUsuario = dr.GetString("NombreUsuario"),
                        Contrasena = dr.GetString("Contrasena"),
                        TipoUsuario = dr.GetString("TipoUsuario")
                    });
                }
            }
            return lista;
        }

        //  Agregar
        public static int Agregar(Usuario u)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "INSERT INTO Usuarios (NombreUsuario, Contrasena, TipoUsuario) VALUES (@n, @c, @t)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@c", u.Contrasena);
                cmd.Parameters.AddWithValue("@t", u.TipoUsuario);
                return cmd.ExecuteNonQuery();
            }
        }

        //  Actualizar
        public static int Actualizar(Usuario u)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE Usuarios SET NombreUsuario=@n, Contrasena=@c, TipoUsuario=@t WHERE IdUsuario=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@c", u.Contrasena);
                cmd.Parameters.AddWithValue("@t", u.TipoUsuario);
                cmd.Parameters.AddWithValue("@id", u.IdUsuario);
                return cmd.ExecuteNonQuery();
            }
        }

        // Eliminar
        public static int Eliminar(int id)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM Usuarios WHERE IdUsuario=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }

        // Verificar login
        public static Usuario Login(string nombre, string contrasena)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT * FROM Usuarios WHERE NombreUsuario=@n AND Contrasena=@c";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@c", contrasena);
                var dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new Usuario
                    {
                        IdUsuario = dr.GetInt32("IdUsuario"),
                        NombreUsuario = dr.GetString("NombreUsuario"),
                        Contrasena = dr.GetString("Contrasena"),
                        TipoUsuario = dr.GetString("TipoUsuario")
                    };
                }
            }
            return null;
        }
    }
}
