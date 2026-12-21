using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUReserva;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosDeUso.CUReserva
{
    public class CUListarReservasPorHorario : ICUListarReservasPorHorario
    {
        private IRepositorioReserva _repoReserva;
        private IRepositorioHorarioDisponible _repoHorario;

        public CUListarReservasPorHorario(
            IRepositorioReserva repoReserva,
            IRepositorioHorarioDisponible repoHorario)
        {
            _repoReserva = repoReserva;
            _repoHorario = repoHorario;
        }

        public IEnumerable<DTOReservaHorario> Ejecutar(
            int horarioId, DateTime fecha)
        {
            HorarioDisponible horario = _repoHorario.GetById(horarioId);

            if (horario == null)
                throw new ReservaException("El horario no existe");

            if (fecha == default)
                throw new ReservaException("La fecha es obligatoria");

            if (horario.DiaSemana != fecha.DayOfWeek)
                throw new ReservaException(
                    "La fecha no corresponde al día del horario");

            return _repoReserva.GetReservasHorario(horarioId, fecha)
                .Select(r => new DTOReservaHorario
                {
                    ReservaId = r.Id,
                    NombreUsuario = r.Usuario.Nombre,
                    EmailUsuario = r.Usuario.Email,
                    Fecha = r.Fecha,
                    Estado = r.Estado.ToString()
                })
                .ToList();
        }
    }
}