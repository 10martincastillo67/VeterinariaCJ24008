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
    public class ProductoDAL
    {
        // LISTAR PRODUCTOS
        public static List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();

            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "SELECT * FROM Productos";
                MySqlCommand cmd = new MySqlCommand(sql, con);

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Producto
                        {
                            IdProducto = dr.GetInt32("IdProducto"),
                            Nombre = dr.GetString("Nombre"),
                            Descripcion = dr.GetString("Descripcion"),
                            Precio = dr.GetDecimal("Precio")
                        });
                    }
                }
            }

            return lista;
        }

        // AGREGAR PRODUCTO
        public static void Agregar(Producto p)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = @"INSERT INTO Productos (Nombre, Descripcion, Precio)
                               VALUES (@Nombre, @Descripcion, @Precio)";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", p.Descripcion);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);

                cmd.ExecuteNonQuery();
            }
        }

        // ACTUALIZAR PRODUCTO
        public static void Actualizar(Producto p)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = @"UPDATE Productos SET 
                               Nombre=@Nombre, 
                               Descripcion=@Descripcion, 
                               Precio=@Precio
                               WHERE IdProducto=@IdProducto";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@IdProducto", p.IdProducto);
                cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", p.Descripcion);
                cmd.Parameters.AddWithValue("@Precio", p.Precio);

                cmd.ExecuteNonQuery();
            }
        }

        // ELIMINAR PRODUCTO
        public static void Eliminar(int id)
        {
            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = "DELETE FROM Productos WHERE IdProducto=@IdProducto";
                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@IdProducto", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}