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

            Servicio servicio = _repoServicio.GetById(dto.ServicioId);

            if (servicio == null)
                throw new NegocioException("El servicio no existe");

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