namespace WebApi_UPN_Inventario.Models
{
    public class Producto
    {
        public string cod_producto { get; set; }
        public string dsc_producto { get; set; }
        public string cod_unidad { get; set; }
        public string cod_area { get; set; }
        public int ctd_stock { get; set; }
        
    }

    public class Producto2
    {
        public string cod_producto { get; set; }
        public string dsc_producto { get; set; }
        public string cod_unidad { get; set; }
        public string dsc_unidad { get; set; }
        public string cod_area { get; set; }
        public string dsc_area { get; set; }
        public string dsc_ubicacion { get; set; }
        public int ctd_stock { get; set; }
    }
}
