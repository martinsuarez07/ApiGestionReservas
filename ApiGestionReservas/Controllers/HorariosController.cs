using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.HorarioDisponible;
using LogicaNegocio.Excepciones;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ApiGestionReservas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "1,2")]
    public class HorariosController : ControllerBase
    {
        // NUEVO
        private ICUAltaHorarioDisponible _cuAltaHorarioDisponible;

        private ICUListarHorariosPorDia _cuListarHorariosPorDia;
        private ICUListarHorarios _cuListarHorarios;
        private ICUBuscarHorarioPorId _cuBuscarHorarioPorId;
        private ICUModificarHorario _cuModificarHorario;
        private ICUBajaHorario _cuBajaHorario;

        public HorariosController(
            ICUAltaHorarioDisponible cuAltaHorarioDisponible,
            ICUListarHorariosPorDia cuListarHorariosPorDia,
            ICUListarHorarios cuListarHorarios,
            ICUBuscarHorarioPorId cuBuscarHorarioPorId,
            ICUModificarHorario cuModificarHorario,
            ICUBajaHorario cuBajaHorario)
        {
            // NUEVO
            _cuAltaHorarioDisponible = cuAltaHorarioDisponible;

            _cuListarHorariosPorDia = cuListarHorariosPorDia;
            _cuListarHorarios = cuListarHorarios;
            _cuBuscarHorarioPorId = cuBuscarHorarioPorId;
            _cuModificarHorario = cuModificarHorario;
            _cuBajaHorario = cuBajaHorario;
        }

        // NUEVO ENDPOINT
        [Authorize(Roles = "1")]
        [HttpPost]
        public IActionResult Alta(
            [FromBody] DTOAltaHorarioDisponible dto)
        {
            try
            {
                _cuAltaHorarioDisponible.Ejecutar(dto);

                return StatusCode(
                    201,
                    "Horario creado correctamente"
                );
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    "Ocurrió un error al crear el horario"
                );
            }
        }

        [HttpGet("dia")]
        public IActionResult ListarPorDia([FromQuery] DateTime fecha)
        {
            try
            {
                var horarios = _cuListarHorariosPorDia.Ejecutar(fecha);

                return Ok(horarios);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        public IActionResult Listar()
        {
            try
            {
                var horarios = _cuListarHorarios.Ejecutar();

                return Ok(horarios);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            try
            {
                var horario = _cuBuscarHorarioPorId.Ejecutar(id);

                return Ok(horario);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Authorize(Roles = "1")]
        [HttpPut("{id}")]
        public IActionResult Modificar(
            int id, [FromBody] DTOModificarHorario dto)
        {
            try
            {
                if (id != dto.Id)
                {
                    return BadRequest(
                        "El id de la URL no coincide con el id del horario"
                    );
                }

                _cuModificarHorario.Ejecutar(dto);

                return Ok("Horario modificado correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    "Ocurrió un error al modificar el horario"
                );
            }
        }

        [Authorize(Roles = "1")]
        [HttpDelete("{id}")]
        public IActionResult Baja(int id)
        {
            try
            {
                _cuBajaHorario.Ejecutar(id);

                return Ok("Horario dado de baja correctamente");
            }
            catch (NegocioException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    "Ocurrió un error al dar de baja el horario"
                );
            }
        }
    }
}