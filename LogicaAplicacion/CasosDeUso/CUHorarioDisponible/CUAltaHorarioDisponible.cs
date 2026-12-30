using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.HorarioDisponible;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;
using System.Linq;
using System;

namespace LogicaAplicacion.CasosDeUso.CUHorarioDisponible
{
    public class CUAltaHorarioDisponible : ICUAltaHorarioDisponible
    {
        private IRepositorioHorarioDisponible _repoHorario;
        private IRepositorioServicio _repoServicio;

        public CUAltaHorarioDisponible(
            IRepositorioHorarioDisponible repoHorario,
            IRepositorioServicio repoServicio)
        {
            _repoHorario = repoHorario;
            _repoServicio = repoServicio;
        }

        public void Ejecutar(DTOAltaHorarioDisponible dto)
        {
            if (dto == null)
                throw new NegocioException("Los datos son obligatorios");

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

            // NUEVO: Validar servicio activo
            if (!servicio.Activo)
                throw new NegocioException("El servicio no está activo");

            // NUEVO: Validar negocio
            if (servicio.Negocio == null)
                throw new NegocioException("El negocio no existe");

            if (!servicio.Negocio.Activo)
                throw new NegocioException("El negocio no está activo");

            // NUEVO: Validar duración
            TimeSpan duracionHorario = dto.HoraFin - dto.HoraInicio;

            if (duracionHorario != TimeSpan.FromMinutes(servicio.DuracionMinutos))
                throw new NegocioException("La duración del horario debe coincidir con la duración del servicio");

            // NUEVO: Validar cupo máximo
            if (dto.CupoMaximo > servicio.CupoMaximo)
                throw new NegocioException("El cupo del horario no puede superar el cupo máximo del servicio");

            bool existeSuperposicion = _repoHorario
                .GetHorariosPorDia(dto.DiaSemana)
                .Any(h => h.ServicioId == dto.ServicioId &&
                          h.HoraInicio < dto.HoraFin &&
                          h.HoraFin > dto.HoraInicio);

            if (existeSuperposicion)
                throw new NegocioException("Ya existe un horario superpuesto para este servicio");

            HorarioDisponible horario = new HorarioDisponible
            {
                DiaSemana = dto.DiaSemana,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin,
                CupoMaximo = dto.CupoMaximo,
                ServicioId = dto.ServicioId,
                Activo = true
            };

            _repoHorario.Add(horario);
        }
    }
}