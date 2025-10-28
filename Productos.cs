using System;

namespace Transacciones
{
    public class Producto
    {
        public int ProductoID { get; set; }
        public string CodigoBarras { get; set; }
        public string Nombre { get; set; }
        public bool Descontinuado { get; set; }
        public decimal PrecioVenta { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}