using MySql.Data.MySqlClient;

namespace Transacciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dgvVenta.AllowUserToAddRows = false;
        }

        private void btnDescontinuar_Click(object sender, EventArgs e)
        {
            if (dgvVenta.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Sin seleccion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idProducto = Convert.ToInt32(dgvVenta.CurrentRow.Cells["ProductoID"].Value);
            string nombreProducto = dgvVenta.CurrentRow.Cells["Nombre"].Value.ToString();

            if (MessageBox.Show($"¿Seguro de descontinuar el producto '{nombreProducto}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            MySqlConnection conn = null;
            MySqlTransaction transaccion = null;

            try
            {
                conn = ConexionBD.ObtenerConexion();
                conn.Open();
                transaccion = conn.BeginTransaction();

                string query = "UPDATE Productos SET Descontinuado = TRUE WHERE ProductoID = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Transaction = transaccion;
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        transaccion.Commit();
                        MessageBox.Show("Producto descontinuado.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        dgvVenta.CurrentRow.Cells["Descontinuado"].Value = true;
                    }
                    else
                    {
                        transaccion.Rollback();
                        MessageBox.Show("No se pudo encontrar el producto para descontinuar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                try { transaccion?.Rollback(); } catch { }
                MessageBox.Show("Error al descontinuar el producto: " + ex.Message, "Error en Transacción", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }


        private void txtCodigoBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string codigoLeido = txtCodigoBarras.Text.Trim();

                if (string.IsNullOrEmpty(codigoLeido))
                {
                    return;
                }

                string query = "SELECT ProductoID, CodigoBarras, Nombre, Descontinuado, PrecioVenta, Descripcion, FechaCreacion FROM Productos WHERE CodigoBarras = @codigo";

                try
                {
                    using (MySqlConnection conn = ConexionBD.ObtenerConexion())
                    {
                        conn.Open();
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@codigo", codigoLeido);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    dgvVenta.Rows.Add(
                                        reader["ProductoID"],
                                        reader["CodigoBarras"],
                                        reader["Nombre"],
                                        reader["Descontinuado"],
                                        reader["PrecioVenta"],
                                        reader["Descripcion"],
                                        reader["FechaCreacion"]
                                    );
                                }
                                else
                                {
                                    MessageBox.Show("Producto no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                finally
                {
                    txtCodigoBarras.Clear();
                    txtCodigoBarras.Focus();
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigoLeido = txtCodigoBarras.Text.Trim();

            if (string.IsNullOrEmpty(codigoLeido))
            {
                return;
            }

            string query = "SELECT ProductoID, CodigoBarras, Nombre, Descontinuado, PrecioVenta, Descripcion, FechaCreacion FROM Productos WHERE CodigoBarras = @codigo";

            try
            {
                using (MySqlConnection conn = ConexionBD.ObtenerConexion())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@codigo", codigoLeido);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                dgvVenta.Rows.Add(
                                    reader["ProductoID"],
                                    reader["CodigoBarras"],
                                    reader["Nombre"],
                                    reader["Descontinuado"],
                                    reader["PrecioVenta"],
                                    reader["Descripcion"],
                                    reader["FechaCreacion"]
                                );
                            }
                            else
                            {
                                MessageBox.Show("Producto no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error de Conexion", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                txtCodigoBarras.Clear();
                txtCodigoBarras.Focus();
            }
        }
    }
}