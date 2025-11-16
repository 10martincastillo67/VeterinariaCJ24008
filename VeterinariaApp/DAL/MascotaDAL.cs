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
    public class MascotaDAL
    {
        //Listar mascotas con nombre del cliente (JOIN)
        public static List<Mascota> Listar()
        {
            var lista = new List<Mascota>();
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = @"SELECT m.IdMascota, m.NombreMascota, m.Especie, m.Edad,
                                      c.IdCliente, CONCAT(c.Nombres, ' ', c.Apellidos) AS NombreCliente
                               FROM Mascotas m
                               INNER JOIN Clientes c ON m.IdCliente = c.IdCliente";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Mascota
                    {
                        IdMascota = dr.GetInt32("IdMascota"),
                        NombreMascota = dr.GetString("NombreMascota"),
                        Especie = dr.GetString("Especie"),
                        Edad = dr.GetInt32("Edad"),
                        IdCliente = dr.GetInt32("IdCliente"),
                        NombreCliente = dr.GetString("NombreCliente")
                    });
                }
            }
            return lista;
        }

        // Agregar
        public static int Agregar(Mascota m)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "INSERT INTO Mascotas (IdCliente, NombreMascota, Especie, Edad) VALUES (@idc, @n, @e, @edad)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idc", m.IdCliente);
                cmd.Parameters.AddWithValue("@n", m.NombreMascota);
                cmd.Parameters.AddWithValue("@e", m.Especie);
                cmd.Parameters.AddWithValue("@edad", m.Edad);
                return cmd.ExecuteNonQuery();
            }
        }

        // Actualizar
        public static int Actualizar(Mascota m)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE Mascotas SET IdCliente=@idc, NombreMascota=@n, Especie=@e, Edad=@edad WHERE IdMascota=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@idc", m.IdCliente);
                cmd.Parameters.AddWithValue("@n", m.NombreMascota);
                cmd.Parameters.AddWithValue("@e", m.Especie);
                cmd.Parameters.AddWithValue("@edad", m.Edad);
                cmd.Parameters.AddWithValue("@id", m.IdMascota);
                return cmd.ExecuteNonQuery();
            }
        }

        // Eliminar
        public static int Eliminar(int id)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM Mascotas WHERE IdMascota=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}