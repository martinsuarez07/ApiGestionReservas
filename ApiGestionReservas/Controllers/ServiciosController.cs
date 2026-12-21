using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUServicio;
using LogicaNegocio.Excepciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionReservas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "1")]
    public class ServiciosController : ControllerBase
    {
        private ICUAltaServicio _cuAltaServicio;
        private ICUListarServicios _cuListarServicios;
        private ICUBuscarServicioPorId _cuBuscarServicioPorId;
        private ICUModificarServicio _cuModificarServicio;
        private ICUBajaServicio _cuBajaServicio;
        private ICUListarServiciosPorNegocio _cuListarServiciosPorNegocio;

        public ServiciosController(
            ICUAltaServicio cuAltaServicio,
            ICUListarServicios cuListarServicios,
            ICUBuscarServicioPorId cuBuscarServicioPorId,
            ICUModificarServicio cuModificarServicio,
            ICUBajaServicio cuBajaServicio,
            ICUListarServiciosPorNegocio cuListarServiciosPorNegocio)
        {
            _cuAltaServicio = cuAltaServicio;
            _cuListarServicios = cuListarServicios;
            _cuBuscarServicioPorId = cuBuscarServicioPorId;
            _cuModificarServicio = cuModificarServicio;
            _cuBajaServicio = cuBajaServicio;
            _cuListarServiciosPorNegocio = cuListarServiciosPorNegocio;
        }

        [HttpPost]
        public IActionResult Alta(DTOAltaServicio dto)
        {
            try
            {
                _cuAltaServicio.Ejecutar(dto);

                return StatusCode(201,
                    "Servicio creado correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al crear el servicio");
            }
        }

        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                return Ok(_cuListarServicios.Ejecutar());
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al listar los servicios");
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult BuscarPorId(int id)
        {
            try
            {
                return Ok(_cuBuscarServicioPorId.Ejecutar(id));
            }
            catch (NegocioException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al buscar el servicio");
            }
        }

        [HttpPut("{id:int}")]
        public IActionResult Modificar(
            int id, DTOModificarServicio dto)
        {
            try
            {
                if (dto == null || id != dto.Id)
                    return BadRequest(
                        "Los datos o el ID del servicio no son correctos");

                _cuModificarServicio.Ejecutar(dto);

                return Ok("Servicio modificado correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al modificar el servicio");
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Baja(int id)
        {
            try
            {
                _cuBajaServicio.Ejecutar(id);

                return Ok("Servicio dado de baja correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al dar de baja el servicio");
            }
        }

        [HttpGet("negocio/{negocioId:int}")]
        public IActionResult ListarPorNegocio(int negocioId)
        {
            try
            {
                return Ok(
                    _cuListarServiciosPorNegocio.Ejecutar(negocioId));
            }
            catch (NegocioException e)
            {
                return NotFound(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al listar los servicios del negocio");
            }
        }
    }
}