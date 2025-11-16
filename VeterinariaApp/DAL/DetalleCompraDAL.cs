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
    public class DetalleCompraDAL
    {
        // Devuelve la lista de detalles de una compra (JOIN para nombre del producto)
        public static List<DetalleCompra> ListarPorCompra(int idCompra)
        {
            var lista = new List<DetalleCompra>();

            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT d.IdDetalle, d.IdCompra, d.IdProducto, d.Cantidad,
                           d.PrecioUnitario, d.Subtotal,
                           p.Nombre AS NombreProducto
                    FROM DetalleCompra d
                    INNER JOIN Productos p ON d.IdProducto = p.IdProducto
                    WHERE d.IdCompra = @IdCompra
                ";

                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@IdCompra", idCompra);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new DetalleCompra
                            {
                                IdDetalle = dr.GetInt32("IdDetalle"),
                                IdCompra = dr.GetInt32("IdCompra"),
                                IdProducto = dr.GetInt32("IdProducto"),
                                Cantidad = dr.GetInt32("Cantidad"),
                                PrecioUnitario = dr.GetDecimal("PrecioUnitario"),
                                Subtotal = dr.GetDecimal("Subtotal"),
                                NombreProducto = dr.IsDBNull(dr.GetOrdinal("NombreProducto")) ? "" : dr.GetString("NombreProducto")
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }
}
