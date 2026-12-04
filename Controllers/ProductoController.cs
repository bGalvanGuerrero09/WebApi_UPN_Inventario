using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System;
using System.Data.SqlClient;
using WebApi_UPN_Inventario.Models;
using System.Collections.Generic;

namespace WebApi_UPN_Inventario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : Controller
    {
        WebApi_UPN_Inventario.Conexion.Conexion Conexion = new WebApi_UPN_Inventario.Conexion.Conexion();

        [HttpPut]
        [Route("InsertarProducto")]
        public IActionResult InsertarProducto([FromBody] Producto obj)
        {
            try
            {
                string cadenaSQL = Conexion.IdentificarCadena("");

                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();

                    var cmd = new SqlCommand("usp_upn_Insertar_Producto", conexion);

                    cmd.Parameters.AddWithValue("opcion", 1);
                    cmd.Parameters.AddWithValue("cod_producto", obj.cod_producto == null ? "" : obj.cod_producto);
                    cmd.Parameters.AddWithValue("dsc_producto", obj.dsc_producto == null ? "" : obj.dsc_producto);
                    cmd.Parameters.AddWithValue("cod_unidad", obj.cod_unidad == null ? "" : obj.cod_unidad);
                    cmd.Parameters.AddWithValue("cod_area", obj.cod_area == null ? "" : obj.cod_area);
                    cmd.Parameters.AddWithValue("ctd_stock", Convert.ToInt32(obj.ctd_stock));

                    cmd.CommandType = CommandType.StoredProcedure;
                    var cod_producto = cmd.ExecuteScalar();

                    return StatusCode(StatusCodes.Status200OK, new { mensaje = "Guardado", cod_producto = cod_producto });

                }
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { mensaje = error.Message }
                );
            }
        }


        [HttpPut]
        [Route("ActualizarProducto")]
        public IActionResult ActualizarProducto([FromBody] Producto obj)
        {
            try
            {
                string cadenaSQL = Conexion.IdentificarCadena("");

                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();

                    var cmd = new SqlCommand("usp_upn_Actualizar_Producto", conexion);

                    cmd.Parameters.AddWithValue("opcion", 1);
                    cmd.Parameters.AddWithValue("cod_producto", obj.cod_producto == null ? "" : obj.cod_producto);
                    cmd.Parameters.AddWithValue("dsc_producto", obj.dsc_producto == null ? "" : obj.dsc_producto);
                    cmd.Parameters.AddWithValue("cod_unidad", obj.cod_unidad == null ? "" : obj.cod_unidad);
                    cmd.Parameters.AddWithValue("cod_area", obj.cod_area == null ? "" : obj.cod_area);
                    cmd.Parameters.AddWithValue("ctd_stock", Convert.ToInt32(obj.ctd_stock));

                    cmd.CommandType = CommandType.StoredProcedure;
                    var cod_producto = cmd.ExecuteScalar();

                    return StatusCode(StatusCodes.Status200OK, new { mensaje = "Guardado", cod_producto = cod_producto });

                }
               
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { mensaje = error.Message }
                );
            }
        }


        [HttpGet]
        [Route("ListarProducto")]
        public IActionResult ListarProducto()
        {
            List<Producto2> lista = new List<Producto2>();
            string cadenaSQL = Conexion.IdentificarCadena("");

            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();

                    var cmd = new SqlCommand("usp_upn_Consultar_Producto", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@opcion", 2);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Producto2
                            {
                                cod_producto = rd["cod_producto"] == DBNull.Value ? "" : rd["cod_producto"].ToString(),
                                dsc_producto = rd["dsc_producto"] == DBNull.Value ? "" : rd["dsc_producto"].ToString(),
                                cod_unidad = rd["cod_unidad"] == DBNull.Value ? "" : rd["cod_unidad"].ToString(),
                                dsc_unidad = rd["dsc_unidad"] == DBNull.Value ? "" : rd["dsc_unidad"].ToString(),
                                cod_area = rd["cod_area"] == DBNull.Value ? "" : rd["cod_area"].ToString(),
                                dsc_area = rd["dsc_area"] == DBNull.Value ? "" : rd["dsc_area"].ToString(),
                                dsc_ubicacion = rd["dsc_ubicacion"] == DBNull.Value ? "" : rd["dsc_ubicacion"].ToString(),
                                ctd_stock = Convert.ToInt32(rd["ctd_stock"])
                            });
                        }
                    }
                }

                return StatusCode(
                    StatusCodes.Status200OK,
                    new { mensaje = "OK", response = lista }
                );
            }
            catch (Exception error)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { mensaje = error.Message, response = lista }
                );
            }
        }




        [HttpGet]
        [Route("ObtenerProducto/{cod_producto}")]
        public IActionResult ObtenerProducto(string cod_producto)
        {
            string cadenaSQL = Conexion.IdentificarCadena("");

            Producto2 obj = new Producto2();

            using (var conexion = new SqlConnection(cadenaSQL))
            {
                SqlCommand cmd = new SqlCommand("usp_upn_Consultar_Producto", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@opcion", 1);
                cmd.Parameters.AddWithValue("@cod_producto", cod_producto);

                try
                {
                    conexion.Open();

                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            obj = new Producto2()
                            {
                                cod_producto = rd["cod_producto"] == DBNull.Value ? "" : rd["cod_producto"].ToString(),
                                dsc_producto = rd["dsc_producto"] == DBNull.Value ? "" : rd["dsc_producto"].ToString(),
                                cod_unidad = rd["cod_unidad"] == DBNull.Value ? "" : rd["cod_unidad"].ToString(),
                                dsc_unidad = rd["dsc_unidad"] == DBNull.Value ? "" : rd["dsc_unidad"].ToString(),
                                cod_area = rd["cod_area"] == DBNull.Value ? "" : rd["cod_area"].ToString(),
                                dsc_area = rd["dsc_area"] == DBNull.Value ? "" : rd["dsc_area"].ToString(),
                                dsc_ubicacion = rd["dsc_ubicacion"] == DBNull.Value ? "" : rd["dsc_ubicacion"].ToString(),
                                ctd_stock = Convert.ToInt32(rd["ctd_stock"])
                            };
                        }
                    }

                    string mensaje = "OK";

                    if (obj == null)
                    {
                        mensaje = "Datos incorrectos";
                    }

                    return StatusCode(
                        StatusCodes.Status200OK,
                        new { mensaje, response = obj }
                    );
                }
                catch (Exception error)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        new { mensaje = error.Message, response = obj }
                    );
                }
            }
        }

    }
}
