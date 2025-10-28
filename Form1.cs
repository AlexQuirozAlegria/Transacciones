using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Transacciones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dgvVenta.AllowUserToAddRows = false;
        }

        private void AgregarProductoPorCodigo(string codigoLeido) {
            if (string.IsNullOrEmpty(codigoLeido)) {
                return;
            }

            try {
                Producto p = ProductoDatos.BuscarPorCodigo(codigoLeido);

                if(p != null) {
                    if(p.Descontinuado) {
                        MessageBox.Show("Producto descontinuado", "Producto Descontinuado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int idProductoEncontrado = p.ProductoID;
                    foreach(DataGridViewRow row in dgvVenta.Rows) {
                        if(row.Cells["ProductoID"].Value != null && Convert.ToInt32(row.Cells["ProductoID"].Value) == idProductoEncontrado) {
                            MessageBox.Show("Producto ya esta listado", "Producto Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    dgvVenta.Rows.Add(
                        p.ProductoID,
                        p.CodigoBarras,
                        p.Nombre,
                        p.Descontinuado,
                        p.PrecioVenta,
                        p.Descripcion,
                        p.FechaCreacion
                    );
                }
                else {
                    MessageBox.Show("Producto no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex) {
                MessageBox.Show("Error de conexion a la BD: " + ex.Message, "Error de Conexion", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally {
                txtCodigoBarras.Clear();
                txtCodigoBarras.Focus();
            }
        }

        private void txtCodigoBarras_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true;
                AgregarProductoPorCodigo(txtCodigoBarras.Text.Trim());
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e) {
            AgregarProductoPorCodigo(txtCodigoBarras.Text.Trim());
        }

        private void btnDescontinuar_Click(object sender, EventArgs e) {
            if (dgvVenta.Rows.Count == 0) {
                MessageBox.Show("No hay productos en la lista a descontinuar", "Lista vacia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Descontinuar los {dgvVenta.Rows.Count} productos de la lista?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) {
                return;
            }

            List<int> idsParaDescontinuar = new List<int>();
            foreach (DataGridViewRow row in dgvVenta.Rows) {
                idsParaDescontinuar.Add(Convert.ToInt32(row.Cells["ProductoID"].Value));
            }

            try {
                ProductoDatos.DescontinuarProductos(idsParaDescontinuar);
                MessageBox.Show("Productos descontinuados", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvVenta.Rows.Clear();
            } catch (Exception ex) {
                MessageBox.Show("Error al descontinuar: " + ex.Message, "Error en Transaccion", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }
    }
}