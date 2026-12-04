using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi_UPN_Inventario.Conexion
{
    public class Conexion
    {
        public string IdentificarCadena(string dsc_ruc)
        {
            string cadenaSQL = "";
            cadenaSQL = "Data Source=SERVIDOR; Initial Catalog=BD;User Id=SA; Password=CLAVE; TrustServerCertificate=True;";

            return cadenaSQL;
        }
    }
}
