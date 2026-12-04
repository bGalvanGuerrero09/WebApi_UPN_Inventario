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
    public class InventarioController : Controller
    {
        WebApi_UPN_Inventario.Conexion.Conexion Conexion = new WebApi_UPN_Inventario.Conexion.Conexion();

        [HttpPut]
        [Route("InsertarInventario")]
        public IActionResult InsertarInventario( [FromBody] Inventario obj)
        {
            try
            {
                string cadenaSQL = Conexion.IdentificarCadena("");

                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();

                    var cmd = new SqlCommand("usp_upn_Insertar_Inventario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@opcion", 1);
                    cmd.Parameters.AddWithValue("@num_inventario", Convert.ToInt32(obj.num_inventario) );
                    cmd.Parameters.AddWithValue("@cod_producto", obj.cod_producto == null ? "" : obj.cod_producto);
                    cmd.Parameters.AddWithValue("@cod_tipo_movimiento", obj.cod_tipo_movimiento == null ? "" : obj.cod_tipo_movimiento);
                    cmd.Parameters.AddWithValue("@ctd_movimiento", Convert.ToInt32(obj.ctd_movimiento));
                    cmd.Parameters.AddWithValue("@cod_usuario", obj.cod_usuario == null ? "" : obj.cod_usuario);
                    cmd.CommandType = CommandType.StoredProcedure;
                    var num_inventario = cmd.ExecuteScalar();

                    return StatusCode(StatusCodes.Status200OK, new { mensaje = "Guardado", num_inventario = num_inventario });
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
        [Route("ListarInventario")]
        public IActionResult ListarInventario()
        {
            List<Inventario2> lista = new List<Inventario2>();

            string cadenaSQL = Conexion.IdentificarCadena("");

            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();

                    var cmd = new SqlCommand("usp_upn_Consultar_Inventario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@opcion", 1);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Inventario2
                            {
                                num_inventario = rd["num_inventario"] == DBNull.Value ? 0 : Convert.ToInt32(rd["num_inventario"]),
                                cod_producto = rd["cod_producto"] == DBNull.Value ? "" : rd["cod_producto"].ToString(),
                                dsc_producto = rd["dsc_producto"] == DBNull.Value ? "" : rd["dsc_producto"].ToString(),
                                cod_unidad = rd["cod_unidad"] == DBNull.Value ? "" : rd["cod_unidad"].ToString(),
                                dsc_unidad = rd["dsc_unidad"] == DBNull.Value ? "" : rd["dsc_unidad"].ToString(),
                                cod_area = rd["cod_area"] == DBNull.Value ? "" : rd["cod_area"].ToString(),
                                dsc_area = rd["dsc_area"] == DBNull.Value ? "" : rd["dsc_area"].ToString(),
                                dsc_ubicacion = rd["dsc_ubicacion"] == DBNull.Value ? "" : rd["dsc_ubicacion"].ToString(),
                                cod_tipo_movimiento = rd["cod_tipo_movimiento"] == DBNull.Value ? "" : rd["cod_tipo_movimiento"].ToString(),
                                dsc_tipo = rd["dsc_tipo"] == DBNull.Value ? "" : rd["dsc_tipo"].ToString(),
                                fch_movimiento = rd["fch_movimiento"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(rd["fch_movimiento"]),
                                ctd_movimiento = rd["ctd_movimiento"] == DBNull.Value ? 0 : Convert.ToInt32(rd["ctd_movimiento"]),
                                cod_usuario = rd["cod_usuario"] == DBNull.Value ? "" : rd["cod_usuario"].ToString(),
                                dsc_usuario = rd["dsc_usuario"] == DBNull.Value ? "" : rd["dsc_usuario"].ToString()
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
        [Route("ListarInventarioxProducto/{cod_producto}")]
        public IActionResult ListarInventarioxProducto(string cod_producto)
        {
            List<Inventario2> lista = new List<Inventario2>();

            string cadenaSQL = Conexion.IdentificarCadena("");

            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();

                    var cmd = new SqlCommand("usp_upn_Consultar_Inventario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@opcion", 1);
                    cmd.Parameters.AddWithValue("@cod_producto", cod_producto);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Inventario2
                            {
                                num_inventario = rd["num_inventario"] == DBNull.Value ? 0 : Convert.ToInt32(rd["num_inventario"]),
                                cod_producto = rd["cod_producto"] == DBNull.Value ? "" : rd["cod_producto"].ToString(),
                                dsc_producto = rd["dsc_producto"] == DBNull.Value ? "" : rd["dsc_producto"].ToString(),
                                cod_unidad = rd["cod_unidad"] == DBNull.Value ? "" : rd["cod_unidad"].ToString(),
                                dsc_unidad = rd["dsc_unidad"] == DBNull.Value ? "" : rd["dsc_unidad"].ToString(),
                                cod_area = rd["cod_area"] == DBNull.Value ? "" : rd["cod_area"].ToString(),
                                dsc_area = rd["dsc_area"] == DBNull.Value ? "" : rd["dsc_area"].ToString(),
                                dsc_ubicacion = rd["dsc_ubicacion"] == DBNull.Value ? "" : rd["dsc_ubicacion"].ToString(),
                                cod_tipo_movimiento = rd["cod_tipo_movimiento"] == DBNull.Value ? "" : rd["cod_tipo_movimiento"].ToString(),
                                dsc_tipo = rd["dsc_tipo"] == DBNull.Value ? "" : rd["dsc_tipo"].ToString(),
                                fch_movimiento = rd["fch_movimiento"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(rd["fch_movimiento"]),
                                ctd_movimiento = rd["ctd_movimiento"] == DBNull.Value ? 0 : Convert.ToInt32(rd["ctd_movimiento"]),
                                cod_usuario = rd["cod_usuario"] == DBNull.Value ? "" : rd["cod_usuario"].ToString(),
                                dsc_usuario = rd["dsc_usuario"] == DBNull.Value ? "" : rd["dsc_usuario"].ToString()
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
        [Route("ListarInventarioxUsuario/{cod_producto}")]
        public IActionResult ListarInventarioxUsuario(string cod_usuario)
        {
            List<Inventario2> lista = new List<Inventario2>();

            string cadenaSQL = Conexion.IdentificarCadena("");

            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();

                    var cmd = new SqlCommand("usp_upn_Consultar_Inventario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@opcion", 1);
                    cmd.Parameters.AddWithValue("@cod_usuario", cod_usuario);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Inventario2
                            {
                                num_inventario = rd["num_inventario"] == DBNull.Value ? 0 : Convert.ToInt32(rd["num_inventario"]),
                                cod_producto = rd["cod_producto"] == DBNull.Value ? "" : rd["cod_producto"].ToString(),
                                dsc_producto = rd["dsc_producto"] == DBNull.Value ? "" : rd["dsc_producto"].ToString(),
                                cod_unidad = rd["cod_unidad"] == DBNull.Value ? "" : rd["cod_unidad"].ToString(),
                                dsc_unidad = rd["dsc_unidad"] == DBNull.Value ? "" : rd["dsc_unidad"].ToString(),
                                cod_area = rd["cod_area"] == DBNull.Value ? "" : rd["cod_area"].ToString(),
                                dsc_area = rd["dsc_area"] == DBNull.Value ? "" : rd["dsc_area"].ToString(),
                                dsc_ubicacion = rd["dsc_ubicacion"] == DBNull.Value ? "" : rd["dsc_ubicacion"].ToString(),
                                cod_tipo_movimiento = rd["cod_tipo_movimiento"] == DBNull.Value ? "" : rd["cod_tipo_movimiento"].ToString(),
                                dsc_tipo = rd["dsc_tipo"] == DBNull.Value ? "" : rd["dsc_tipo"].ToString(),
                                fch_movimiento = rd["fch_movimiento"] == DBNull.Value ? new DateTime() : Convert.ToDateTime(rd["fch_movimiento"]),
                                ctd_movimiento = rd["ctd_movimiento"] == DBNull.Value ? 0 : Convert.ToInt32(rd["ctd_movimiento"]),
                                cod_usuario = rd["cod_usuario"] == DBNull.Value ? "" : rd["cod_usuario"].ToString(),
                                dsc_usuario = rd["dsc_usuario"] == DBNull.Value ? "" : rd["dsc_usuario"].ToString()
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
    }
}
