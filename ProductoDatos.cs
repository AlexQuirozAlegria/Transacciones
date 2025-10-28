using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Transacciones
{
    public static class ProductoDatos
    {
        public static Producto BuscarPorCodigo(string codigo)
        {
            string query = "SELECT ProductoID, CodigoBarras, Nombre, Descontinuado, PrecioVenta, Descripcion, FechaCreacion FROM Productos WHERE CodigoBarras = @codigo";
            Producto productoEncontrado = null;

            using (MySqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@codigo", codigo);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            productoEncontrado = new Producto
                            {
                                ProductoID = Convert.ToInt32(reader["ProductoID"]),
                                CodigoBarras = reader["CodigoBarras"].ToString(),
                                Nombre = reader["Nombre"].ToString(),
                                Descontinuado = Convert.ToBoolean(reader["Descontinuado"]),
                                PrecioVenta = Convert.ToDecimal(reader["PrecioVenta"]),
                                Descripcion = reader["Descripcion"].ToString(),
                                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
                            };
                        }
                    }
                }
            }
            return productoEncontrado;
        }

        public static void DescontinuarProductos(List<int> ids)
        {
            MySqlConnection conn = null;
            MySqlTransaction transaccion = null;

            try
            {
                conn = ConexionBD.ObtenerConexion();
                conn.Open();
                transaccion = conn.BeginTransaction();

                string query = "UPDATE Productos SET Descontinuado = TRUE WHERE ProductoID = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn)) {
                    cmd.Transaction = transaccion;
                    cmd.Parameters.Add("@id", MySqlDbType.Int32);

                    foreach (int id in ids) {
                        cmd.Parameters["@id"].Value = id;
                        cmd.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                }
            }
            catch (Exception)
            {
                try { transaccion?.Rollback(); } catch { }
                throw;
            }
            finally
            {
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}