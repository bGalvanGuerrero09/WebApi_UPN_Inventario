using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Azure.Core.HttpHeader;
using System.Collections.Generic;
using System.Data;
using System;
using WebApi_UPN_Inventario.Models;
using System.Data.SqlClient;

namespace WebApi_UPN_Inventario.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CombosController : Controller
    {
        WebApi_UPN_Inventario.Conexion.Conexion Conexion = new WebApi_UPN_Inventario.Conexion.Conexion();

        [HttpGet]
        [Route("ListarTipo")]
        public IActionResult ListarTipo()
        {
            List<Combos> lista = new List<Combos>();
            string cadenaSQL = Conexion.IdentificarCadena("");
            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();
                    var cmd = new SqlCommand("usp_upn_Consultar_Combos", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@opcion", 1);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Combos
                            {
                                codvar = rd["codvar"] == null ? "" : rd["codvar"].ToString(),
                                desvar1 = rd["desvar1"] == null ? "" : rd["desvar1"].ToString(),
                            });
                        }

                    }
                }
                return StatusCode(StatusCodes.Status200OK, new { mensaje = "OK", response = lista });
            }
            catch (Exception error)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = error.Message, response = lista });
            }
        }

        [HttpGet]
        [Route("ListarUnidad")]
        public IActionResult ListarUnidad()
        {
            List<Combos> lista = new List<Combos>();
            string cadenaSQL = Conexion.IdentificarCadena("");
            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();
                    var cmd = new SqlCommand("usp_upn_Consultar_Combos", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@opcion", 2);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Combos
                            {
                                codvar = rd["codvar"] == null ? "" : rd["codvar"].ToString(),
                                desvar1 = rd["desvar1"] == null ? "" : rd["desvar1"].ToString(),
                            });
                        }

                    }
                }
                return StatusCode(StatusCodes.Status200OK, new { mensaje = "OK", response = lista });
            }
            catch (Exception error)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = error.Message, response = lista });
            }
        }


        [HttpGet]
        [Route("ListarArea")]
        public IActionResult ListarArea()
        {
            List<Combos> lista = new List<Combos>();
            string cadenaSQL = Conexion.IdentificarCadena("");
            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();
                    var cmd = new SqlCommand("usp_upn_Consultar_Combos", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@opcion", 3);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Combos
                            {
                                codvar = rd["codvar"] == null ? "" : rd["codvar"].ToString(),
                                desvar1 = rd["desvar1"] == null ? "" : rd["desvar1"].ToString(),
                            });
                        }

                    }
                }
                return StatusCode(StatusCodes.Status200OK, new { mensaje = "OK", response = lista });
            }
            catch (Exception error)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = error.Message, response = lista });
            }
        }


        [HttpGet]
        [Route("ListarUsuario")]
        public IActionResult ListarUsuario()
        {
            List<Combos> lista = new List<Combos>();
            string cadenaSQL = Conexion.IdentificarCadena("");
            try
            {
                using (var conexion = new SqlConnection(cadenaSQL))
                {
                    conexion.Open();
                    var cmd = new SqlCommand("usp_upn_Consultar_Combos", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@opcion", 4);

                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lista.Add(new Combos
                            {
                                codvar = rd["codvar"] == null ? "" : rd["codvar"].ToString(),
                                desvar1 = rd["desvar1"] == null ? "" : rd["desvar1"].ToString(),
                            });
                        }

                    }
                }
                return StatusCode(StatusCodes.Status200OK, new { mensaje = "OK", response = lista });
            }
            catch (Exception error)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = error.Message, response = lista });
            }
        }


    }
}
