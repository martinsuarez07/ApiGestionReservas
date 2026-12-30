using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.HorarioDisponible;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;
using System;
using System.Linq;

namespace LogicaAplicacion.CasosDeUso.CUHorarioDisponible
{
    public class CUModificarHorario : ICUModificarHorario
    {
        private IRepositorioHorarioDisponible _repoHorario;
        private IRepositorioServicio _repoServicio;
        private IRepositorioReserva _repoReserva;

        public CUModificarHorario(
            IRepositorioHorarioDisponible repoHorario,
            IRepositorioServicio repoServicio,
            IRepositorioReserva repoReserva)
        {
            _repoHorario = repoHorario;
            _repoServicio = repoServicio;
            _repoReserva = repoReserva;
        }

        public void Ejecutar(DTOModificarHorario dto)
        {
            if (dto == null)
                throw new NegocioException("Los datos son obligatorios");

            HorarioDisponible horario = _repoHorario.GetById(dto.Id);

            if (horario == null)
                throw new NegocioException("El horario no existe");

            if (!horario.Activo)
                throw new NegocioException("El horario no está activo");

            if (!Enum.IsDefined(typeof(DayOfWeek), dto.DiaSemana))
                throw new NegocioException("El día de la semana no es válido");

            if (dto.HoraInicio < TimeSpan.Zero ||
                dto.HoraFin >= TimeSpan.FromHours(24))
                throw new NegocioException("Las horas ingresadas no son válidas");

            if (dto.HoraInicio >= dto.HoraFin)
                throw new NegocioException("La hora de inicio debe ser menor a la hora de fin");

            if (dto.CupoMaximo <= 0)
                throw new NegocioException("El cupo máximo debe ser mayor a cero");

            Servicio servicio = _repoServicio.GetServicioPorId(dto.ServicioId);

            if (servicio == null)
                throw new NegocioException("El servicio no existe");

            if (!servicio.Activo)
                throw new NegocioException("El servicio no está activo");

            if (servicio.Negocio == null)
                throw new NegocioException("El negocio no existe");

            if (!servicio.Negocio.Activo)
                throw new NegocioException("El negocio no está activo");

            TimeSpan duracionHorario = dto.HoraFin - dto.HoraInicio;

            if (duracionHorario != TimeSpan.FromMinutes(servicio.DuracionMinutos))
                throw new NegocioException("La duración del horario debe coincidir con la duración del servicio");

            if (dto.CupoMaximo > servicio.CupoMaximo)
                throw new NegocioException("El cupo del horario no puede superar el cupo máximo del servicio");

            // NUEVO: Detectar cambios de día, horas o servicio
            bool cambiaHorario =
                horario.DiaSemana != dto.DiaSemana ||
                horario.HoraInicio != dto.HoraInicio ||
                horario.HoraFin != dto.HoraFin ||
                horario.ServicioId != dto.ServicioId;

            // NUEVO: Proteger las reservas existentes
            if (cambiaHorario &&
                _repoReserva.HorarioTieneReservas(horario.Id))
            {
                throw new NegocioException(
                    "No se puede cambiar el día, las horas o el servicio de un horario que tiene reservas registradas");
            }

            // NUEVO: Controlar la reducción del cupo
            if (dto.CupoMaximo < horario.CupoMaximo)
            {
                int maximoReservas = _repoReserva
                    .ObtenerMaximoReservasPorFecha(
                        horario.Id, DateTime.Today);

                if (dto.CupoMaximo < maximoReservas)
                {
                    throw new NegocioException(
                        $"No se puede reducir el cupo a {dto.CupoMaximo} porque existen fechas con {maximoReservas} reservas confirmadas");
                }
            }

            bool existeSuperposicion = _repoHorario
                .GetHorariosPorDia(dto.DiaSemana)
                .Any(h => h.Id != dto.Id &&
                          h.ServicioId == dto.ServicioId &&
                          h.HoraInicio < dto.HoraFin &&
                          h.HoraFin > dto.HoraInicio);

            if (existeSuperposicion)
                throw new NegocioException("Ya existe un horario superpuesto para este servicio");

            horario.DiaSemana = dto.DiaSemana;
            horario.HoraInicio = dto.HoraInicio;
            horario.HoraFin = dto.HoraFin;
            horario.CupoMaximo = dto.CupoMaximo;
            horario.ServicioId = dto.ServicioId;

            _repoHorario.Update(horario);
        }
    }
}