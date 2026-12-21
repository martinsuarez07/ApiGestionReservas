using DTOs.DataTransferObject;
using LogicaAplicacion.CasosDeUso.CUReserva;
using LogicaAplicacion.ICasosDeUso.ICUReserva;
using LogicaAplicacion.ICasosDeUso.ICUReserva.LogicaAplicacion.ICasosDeUso.ICUReserva;
using LogicaNegocio.Excepciones;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ApiGestionReservas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "1,2")]
    public class ReservasController : ControllerBase
    {
        private ICURegistrarReserva _cuRegistrarReserva;
        private ICUListarReservasUsuario _cuListarReservasUsuario;
        private ICUCancelarReserva _cuCancelarReserva;
        private ICUConfirmarAsistencia _cuConfirmarAsistencia;
        private ICUVerRankingAsistencias _cuVerRankingAsistencias;
        private ICUMarcarNoAsistio _cuMarcarNoAsistio;

        // NUEVO
        private ICUListarReservasPorHorario _cuListarReservasPorHorario;

        public ReservasController(
            ICURegistrarReserva cuRegistrarReserva,
            ICUListarReservasUsuario cuListarReservasUsuario,
            ICUCancelarReserva cuCancelarReserva,
            ICUConfirmarAsistencia cuConfirmarAsistencia,
            ICUVerRankingAsistencias cuVerRankingAsistencias,
            ICUMarcarNoAsistio cuMarcarNoAsistio,
            ICUListarReservasPorHorario cuListarReservasPorHorario)
        {
            _cuRegistrarReserva = cuRegistrarReserva;
            _cuListarReservasUsuario = cuListarReservasUsuario;
            _cuCancelarReserva = cuCancelarReserva;
            _cuConfirmarAsistencia = cuConfirmarAsistencia;
            _cuVerRankingAsistencias = cuVerRankingAsistencias;
            _cuMarcarNoAsistio = cuMarcarNoAsistio;

            // NUEVO
            _cuListarReservasPorHorario = cuListarReservasPorHorario;
        }

        [HttpPost]
        public IActionResult RegistrarReserva([FromBody] DTORegistrarReserva dto)
        {
            try
            {
                if (!int.TryParse(
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                    out int usuarioId))
                {
                    return Unauthorized();
                }

                if (!User.IsInRole("1") && usuarioId != dto.UsuarioId)
                {
                    return Forbid();
                }

                _cuRegistrarReserva.Ejecutar(
                    dto.UsuarioId,
                    dto.HorarioId,
                    dto.Fecha
                );

                return Ok("Reserva registrada correctamente");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public IActionResult ListarReservasUsuario(int usuarioId)
        {
            try
            {
                if (!int.TryParse(
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                    out int usuarioLogueadoId))
                {
                    return Unauthorized();
                }

                if (!User.IsInRole("1") && usuarioLogueadoId != usuarioId)
                {
                    return Forbid();
                }

                var reservas = _cuListarReservasUsuario.Ejecutar(usuarioId);

                return Ok(reservas);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        // NUEVO ENDPOINT
        [Authorize(Roles = "1")]
        [HttpGet("horario/{horarioId}")]
        public IActionResult ListarReservasPorHorario(
            int horarioId, [FromQuery] DateTime fecha)
        {
            try
            {
                var reservas = _cuListarReservasPorHorario
                    .Ejecutar(horarioId, fecha);

                return Ok(reservas);
            }
            catch (ReservaException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(
                    500,
                    "Ocurrió un error al listar las reservas del horario"
                );
            }
        }

        [HttpPut("{reservaId}/cancelar/{usuarioId}")]
        public IActionResult CancelarReserva(int reservaId, int usuarioId)
        {
            try
            {
                if (!int.TryParse(
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                    out int usuarioLogueadoId))
                {
                    return Unauthorized();
                }

                if (!User.IsInRole("1") && usuarioLogueadoId != usuarioId)
                {
                    return Forbid();
                }

                _cuCancelarReserva.Ejecutar(reservaId, usuarioId);

                return Ok("Reserva cancelada correctamente");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Authorize(Roles = "1")]
        [HttpPut("{reservaId}/asistio")]
        public IActionResult ConfirmarAsistencia(int reservaId)
        {
            try
            {
                _cuConfirmarAsistencia.Ejecutar(reservaId);

                return Ok("Asistencia confirmada correctamente");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Authorize(Roles = "1")]
        [HttpGet("ranking")]
        public IActionResult Ranking()
        {
            try
            {
                var ranking = _cuVerRankingAsistencias.Ejecutar();

                return Ok(ranking);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Authorize(Roles = "1")]
        [HttpPut("{reservaId}/noasistio")]
        public IActionResult MarcarNoAsistio(int reservaId)
        {
            try
            {
                _cuMarcarNoAsistio.Ejecutar(reservaId);

                return Ok("Inasistencia registrada correctamente");
            }
            catch (ReservaException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                return StatusCode(500,
                    "Ocurrió un error al registrar la inasistencia");
            }
        }
    }
}