using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using WebApi_UPN_Inventario.Models;

namespace WebApi_UPN_Inventario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogueoController : ControllerBase
    {
        WebApi_UPN_Inventario.Conexion.Conexion Conexion = new WebApi_UPN_Inventario.Conexion.Conexion();

        // [Authorize]
        [HttpGet]
        [Route("LogueoUsuario/{cod_usuario}/{dsc_clave}")]
        public IActionResult LogueoUsuario(string cod_usuario, string dsc_clave)
        {
            string cadenaSQL = Conexion.IdentificarCadena("");

            Usuario obj = new Usuario();
            using (var conexion = new SqlConnection(cadenaSQL))
            {
                SqlCommand cmd = new SqlCommand("usp_upn_Consultar_Usuario", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@opcion", 2);
                cmd.Parameters.AddWithValue("@cod_usuario", cod_usuario);
                cmd.Parameters.AddWithValue("@dsc_clave", dsc_clave);
                try
                {
                    conexion.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            obj = new Usuario()
                            {
                                cod_usuario = cod_usuario,
                                dsc_usuario = rd["dsc_usuario"] == null ? "" : rd["dsc_usuario"].ToString().Trim(),
                                dsc_clave = dsc_clave,
                            };
                        }
                    }
                    string mensaje = "OK";
                    if (obj == null) { mensaje = "Datos incorrectos"; }
                    return StatusCode(StatusCodes.Status200OK, new { mensaje, response = obj });
                }
                catch (Exception error)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = error.Message, response = obj });
                }
            }
        }

    }
}
