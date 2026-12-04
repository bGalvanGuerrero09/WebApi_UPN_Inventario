using System;

namespace WebApi_UPN_Inventario.Models
{
    public class Inventario
    {
        public int num_inventario { get; set; }
        public string cod_producto { get; set; }
        public string cod_tipo_movimiento { get; set; }
        public DateTime? fch_movimiento { get; set; }
        public int ctd_movimiento { get; set; }
        public string cod_usuario { get; set; }
    }


    public class Inventario2
    {
        public int num_inventario { get; set; }
        public string cod_producto { get; set; }
        public string dsc_producto { get; set; }
        public string cod_unidad { get; set; }
        public string dsc_unidad { get; set; }
        public string cod_area { get; set; }
        public string dsc_area { get; set; }
        public string dsc_ubicacion { get; set; }
        public string cod_tipo_movimiento { get; set; }
        public string dsc_tipo { get; set; }
        public DateTime fch_movimiento { get; set; }
        public int ctd_movimiento { get; set; }
        public string cod_usuario { get; set; }
        public string dsc_usuario { get; set; }
    }
}
