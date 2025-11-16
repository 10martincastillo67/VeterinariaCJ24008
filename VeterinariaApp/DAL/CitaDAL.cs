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
    public class CitaDAL
    {
        // (JOIN con mascota)
        public static List<Cita> Listar()
        {
            var lista = new List<Cita>();
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = @"SELECT c.IdCita, c.IdMascota, c.FechaCita, c.HoraCita, 
                                      c.Motivo, c.Estado, m.NombreMascota
                               FROM Citas c
                               INNER JOIN Mascotas m ON c.IdMascota = m.IdMascota";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Cita
                    {
                        IdCita = dr.GetInt32("IdCita"),
                        IdMascota = dr.GetInt32("IdMascota"),
                        FechaCita = dr.GetDateTime("FechaCita"),
                        HoraCita = dr.GetTimeSpan("HoraCita"),
                        Motivo = dr.GetString("Motivo"),
                        Estado = dr.GetString("Estado"),
                        NombreMascota = dr.GetString("NombreMascota")
                    });
                }
            }
            return lista;
        }

        
        public static int Agregar(Cita c)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "INSERT INTO Citas (IdMascota, FechaCita, HoraCita, Motivo, Estado) VALUES (@id, @f, @h, @m, @e)";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", c.IdMascota);
                cmd.Parameters.AddWithValue("@f", c.FechaCita);
                cmd.Parameters.AddWithValue("@h", c.HoraCita);
                cmd.Parameters.AddWithValue("@m", c.Motivo);
                cmd.Parameters.AddWithValue("@e", c.Estado);
                return cmd.ExecuteNonQuery();
            }
        }

        
        public static int Actualizar(Cita c)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "UPDATE Citas SET IdMascota=@id, FechaCita=@f, HoraCita=@h, Motivo=@m, Estado=@e WHERE IdCita=@cid";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", c.IdMascota);
                cmd.Parameters.AddWithValue("@f", c.FechaCita);
                cmd.Parameters.AddWithValue("@h", c.HoraCita);
                cmd.Parameters.AddWithValue("@m", c.Motivo);
                cmd.Parameters.AddWithValue("@e", c.Estado);
                cmd.Parameters.AddWithValue("@cid", c.IdCita);
                return cmd.ExecuteNonQuery();
            }
        }

       
        public static int Eliminar(int id)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM Citas WHERE IdCita=@id";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
