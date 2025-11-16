using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms; // Para MessageBox de debug
using VeterinariaApp.DB;
using VeterinariaApp.Modelos;

namespace VeterinariaApp.DAL
{
    public class CompraDAL
    {
        // Guarda la compra (encabezado) y sus detalles en una transacción
        public static void GuardarCompra(Compra compra, List<DetalleCompra> detalles)
        {
            // ====== VALIDACIÓN PREVIA ======
            if (detalles == null || detalles.Count == 0)
            {
                throw new Exception("La lista de detalles está vacía. Debe agregar al menos un producto.");
            }

            // DEBUG: Verificar datos antes de guardar
            System.Diagnostics.Debug.WriteLine($"=== GUARDAR COMPRA ===");
            System.Diagnostics.Debug.WriteLine($"Cliente: {compra.IdCliente}");
            System.Diagnostics.Debug.WriteLine($"Fecha: {compra.Fecha}");
            System.Diagnostics.Debug.WriteLine($"Total: {compra.Total}");
            System.Diagnostics.Debug.WriteLine($"Cantidad de detalles: {detalles.Count}");

            foreach (var det in detalles)
            {
                System.Diagnostics.Debug.WriteLine($"  - Producto: {det.IdProducto}, Cant: {det.Cantidad}, Precio: {det.PrecioUnitario}");
            }

            using (var con = ConexionBD.ObtenerConexion())
            using (var tran = con.BeginTransaction())
            {
                int idCompra = 0;

                try
                {
                    // ====== 1) INSERTAR ENCABEZADO COMPRA ======
                    string sqlInsertCompra = @"
                        INSERT INTO Compras (IdCliente, Fecha, Total)
                        VALUES (@IdCliente, @Fecha, @Total);
                    ";

                    using (var cmd = new MySqlCommand(sqlInsertCompra, con, tran))
                    {
                        cmd.Parameters.AddWithValue("@IdCliente", compra.IdCliente);
                        cmd.Parameters.AddWithValue("@Fecha", compra.Fecha.Date);
                        cmd.Parameters.AddWithValue("@Total", compra.Total);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine($"Compra insertada, filas afectadas: {filasAfectadas}");
                    }

                    // ====== 2) OBTENER IdCompra GENERADO ======
                    using (var cmdId = new MySqlCommand("SELECT LAST_INSERT_ID()", con, tran))
                    {
                        var resultado = cmdId.ExecuteScalar();
                        idCompra = Convert.ToInt32(resultado);
                        System.Diagnostics.Debug.WriteLine($"IdCompra generado: {idCompra}");

                        if (idCompra <= 0)
                        {
                            throw new Exception("No se pudo obtener el ID de la compra generada");
                        }
                    }

                    // ====== 3) INSERTAR CADA DETALLE ======
                    string sqlInsertDetalle = @"
                        INSERT INTO DetalleCompra
                        (IdCompra, IdProducto, Cantidad, PrecioUnitario, Subtotal)
                        VALUES
                        (@IdCompra, @IdProducto, @Cantidad, @PrecioUnitario, @Subtotal)
                    ";

                    int detalleInsertado = 0;
                    foreach (var det in detalles)
                    {
                        // Validar que el detalle tenga datos válidos
                        if (det.IdProducto <= 0)
                        {
                            throw new Exception($"Detalle con IdProducto inválido: {det.IdProducto}");
                        }

                        if (det.Cantidad <= 0)
                        {
                            throw new Exception($"Detalle con Cantidad inválida: {det.Cantidad}");
                        }

                        using (var cmdDet = new MySqlCommand(sqlInsertDetalle, con, tran))
                        {
                            cmdDet.Parameters.AddWithValue("@IdCompra", idCompra);
                            cmdDet.Parameters.AddWithValue("@IdProducto", det.IdProducto);
                            cmdDet.Parameters.AddWithValue("@Cantidad", det.Cantidad);
                            cmdDet.Parameters.AddWithValue("@PrecioUnitario", det.PrecioUnitario);
                            cmdDet.Parameters.AddWithValue("@Subtotal", det.Subtotal);

                            int filasDetalle = cmdDet.ExecuteNonQuery();
                            detalleInsertado++;

                            System.Diagnostics.Debug.WriteLine(
                                $"Detalle #{detalleInsertado} insertado - " +
                                $"Producto: {det.IdProducto}, " +
                                $"Cantidad: {det.Cantidad}, " +
                                $"Filas afectadas: {filasDetalle}"
                            );
                        }
                    }

                    System.Diagnostics.Debug.WriteLine($"Total detalles insertados: {detalleInsertado}");

                    // ====== 4) COMMIT ======
                    tran.Commit();
                    System.Diagnostics.Debug.WriteLine("=== TRANSACCIÓN COMPLETADA ===");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");

                    try
                    {
                        tran.Rollback();
                        System.Diagnostics.Debug.WriteLine("Rollback ejecutado");
                    }
                    catch (Exception exRollback)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error en rollback: {exRollback.Message}");
                    }

                    // Relanzar con más información
                    throw new Exception(
                        $"Error al guardar compra (IdCompra obtenido: {idCompra}). " +
                        $"Detalles a insertar: {detalles.Count}. " +
                        $"Error: {ex.Message}",
                        ex
                    );
                }
            }
        }

        // Listar compras (JOIN para mostrar nombre del cliente)
        public static List<Compra> Listar()
        {
            var lista = new List<Compra>();

            using (var con = ConexionBD.ObtenerConexion())
            {
                string sql = @"
                    SELECT c.IdCompra, c.IdCliente, c.Fecha, c.Total,
                           cli.Nombres AS NombreCliente
                    FROM Compras c
                    INNER JOIN Clientes cli ON c.IdCliente = cli.IdCliente
                    ORDER BY c.IdCompra DESC
                ";

                using (var cmd = new MySqlCommand(sql, con))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Compra
                        {
                            IdCompra = dr.GetInt32("IdCompra"),
                            IdCliente = dr.GetInt32("IdCliente"),
                            Fecha = dr.GetDateTime("Fecha"),
                            Total = dr.GetDecimal("Total"),
                            NombreCliente = dr.IsDBNull(dr.GetOrdinal("NombreCliente"))
                                ? "" : dr.GetString("NombreCliente")
                        });
                    }
                }
            }

            return lista;
        }

        // Eliminar compra y sus detalles (en una transacción)
        public static void Eliminar(int idCompra)
        {
            using (var con = ConexionBD.ObtenerConexion())
            using (var tran = con.BeginTransaction())
            {
                try
                {
                    // Eliminar detalles primero
                    using (var cmdDet = new MySqlCommand(
                        "DELETE FROM DetalleCompra WHERE IdCompra = @IdCompra", con, tran))
                    {
                        cmdDet.Parameters.AddWithValue("@IdCompra", idCompra);
                        cmdDet.ExecuteNonQuery();
                    }

                    // Eliminar encabezado
                    using (var cmdComp = new MySqlCommand(
                        "DELETE FROM Compras WHERE IdCompra = @IdCompra", con, tran))
                    {
                        cmdComp.Parameters.AddWithValue("@IdCompra", idCompra);
                        cmdComp.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch (Exception ex)
                {
                    try { tran.Rollback(); } catch { }
                    throw new Exception($"Error al eliminar compra: {ex.Message}", ex);
                }
            }
        }
    }
}