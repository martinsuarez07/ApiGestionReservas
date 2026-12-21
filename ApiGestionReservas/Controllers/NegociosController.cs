using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUNegocio;
using LogicaNegocio.Excepciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionReservas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "1")]
    public class NegociosController : ControllerBase
    {
        private ICUAltaNegocio _cuAltaNegocio;
        private ICUListarNegocios _cuListarNegocios;
        private ICUBuscarNegocioPorId _cuBuscarNegocioPorId;
        private ICUModificarNegocio _cuModificarNegocio;
        private ICUBajaNegocio _cuBajaNegocio;

        public NegociosController(
            ICUAltaNegocio cuAltaNegocio,
            ICUListarNegocios cuListarNegocios,
            ICUBuscarNegocioPorId cuBuscarNegocioPorId,
            ICUModificarNegocio cuModificarNegocio,
            ICUBajaNegocio cuBajaNegocio)
        {
            _cuAltaNegocio = cuAltaNegocio;
            _cuListarNegocios = cuListarNegocios;
            _cuBuscarNegocioPorId = cuBuscarNegocioPorId;
            _cuModificarNegocio = cuModificarNegocio;
            _cuBajaNegocio = cuBajaNegocio;
        }

        // ALTA DE NEGOCIO

        [HttpPost]
        public IActionResult Alta(DTOAltaNegocio dto)
        {
            try
            {
                _cuAltaNegocio.Ejecutar(dto);

                return StatusCode(201,
                    "Negocio creado correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al crear el negocio");
            }
        }

        // LISTAR NEGOCIOS

        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                return Ok(_cuListarNegocios.Ejecutar());
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al listar los negocios");
            }
        }

        // BUSCAR NEGOCIO POR ID

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            try
            {
                return Ok(_cuBuscarNegocioPorId.Ejecutar(id));
            }
            catch (NegocioException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al buscar el negocio");
            }
        }

        // MODIFICAR NEGOCIO

        [HttpPut("{id}")]
        public IActionResult Modificar(
            int id, DTOModificarNegocio dto)
        {
            try
            {
                if (dto == null || id != dto.Id)
                {
                    return BadRequest(
                        "Los datos o el ID del negocio no son correctos");
                }

                _cuModificarNegocio.Ejecutar(dto);

                return Ok("Negocio modificado correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al modificar el negocio");
            }
        }

        // BAJA LOGICA

        [HttpDelete("{id}")]
        public IActionResult Baja(int id)
        {
            try
            {
                _cuBajaNegocio.Ejecutar(id);

                return Ok("Negocio dado de baja correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al dar de baja el negocio");
            }
        }
    }
}