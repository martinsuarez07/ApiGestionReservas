using LogicaAccesoDatos;
using LogicaNegocio.Entidades;
using LogicaNegocio.Enumerados;
using LogicaNegocio.IRepositorio;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoADatos.Repositorios
{
    public class RepositorioReserva : Repositorio<Reserva>, IRepositorioReserva

    {
        public RepositorioReserva(ApplicationDbContext context)
            : base(context)
        {
        }

        public bool ExisteReserva(int usuarioId, int horarioId, DateTime fecha)
        {
            return _context.Reservas.Any(r =>
                r.UsuarioId == usuarioId &&
                r.HorarioDisponibleId == horarioId &&
                r.Fecha.Date == fecha.Date &&
                r.Estado == EstadoReserva.Confirmada);
        }

        public int ContarReservas(int horarioId, DateTime fecha)
        {
            return _context.Reservas.Count(r =>
                r.HorarioDisponibleId == horarioId &&
                r.Fecha.Date == fecha.Date &&
                r.Estado == EstadoReserva.Confirmada);
        }

        public IEnumerable<Reserva> GetReservasUsuario(int usuarioId)
        {
            return _context.Reservas
                .Include(r => r.HorarioDisponible)
                .ThenInclude(h => h.Servicio)
                .Where(r => r.UsuarioId == usuarioId)
                .ToList();
        }

        public IEnumerable<Reserva> GetReservasHorario(
            int horarioId, DateTime fecha)
        {
            return _context.Reservas
                .Include(r => r.Usuario)
                .Where(r =>
                    r.HorarioDisponibleId == horarioId &&
                    r.Fecha.Date == fecha.Date)
                .ToList();
        }

        public IEnumerable<Reserva> GetReservasConAsistencia()
        {
            return _context.Reservas
                .Include(r => r.Usuario)
                .Where(r => r.Estado == EstadoReserva.Asistio)
                .ToList();
        }

        // NUEVO: Verificar si un horario tiene reservas registradas
        public bool HorarioTieneReservas(int horarioId)
        {
            return _context.Reservas.Any(r =>
                r.HorarioDisponibleId == horarioId);
        }

        // NUEVO: Obtener el máximo de reservas confirmadas por fecha
        public int ObtenerMaximoReservasPorFecha(
            int horarioId, DateTime fechaDesde)
        {
            return _context.Reservas
                .Where(r =>
                    r.HorarioDisponibleId == horarioId &&
                    r.Fecha.Date >= fechaDesde.Date &&
                    r.Estado == EstadoReserva.Confirmada)
                .GroupBy(r => r.Fecha.Date)
                .Select(g => g.Count())
                .OrderByDescending(cantidad => cantidad)
                .FirstOrDefault();
        }
    }
}