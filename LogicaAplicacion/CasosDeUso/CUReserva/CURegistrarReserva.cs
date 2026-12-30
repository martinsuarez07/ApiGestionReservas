using LogicaAplicacion.ICasosDeUso.ICUReserva;
using LogicaNegocio.Entidades;
using LogicaNegocio.Enumerados;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;
using System;

namespace LogicaAplicacion.CasosDeUso.CUReserva
{
    public class CURegistrarReserva : ICURegistrarReserva
    {
        private IRepositorioReserva _repoReserva;
        private IRepositorioUsuario _repoUsuario;
        private IRepositorioHorarioDisponible _repoHorario;

        // NUEVO
        private IRepositorioServicio _repoServicio;

        public CURegistrarReserva(
            IRepositorioReserva repoReserva,
            IRepositorioUsuario repoUsuario,
            IRepositorioHorarioDisponible repoHorario,
            IRepositorioServicio repoServicio)
        {
            _repoReserva = repoReserva;
            _repoUsuario = repoUsuario;
            _repoHorario = repoHorario;

            // NUEVO
            _repoServicio = repoServicio;
        }

        public void Ejecutar(int usuarioId, int horarioId, DateTime fecha)
        {
            Usuario usuario = _repoUsuario.GetById(usuarioId);

            if (usuario == null)
            {
                throw new ReservaException("El usuario no existe");
            }

            if (!usuario.Activo)
            {
                throw new ReservaException("El usuario no está habilitado");
            }

            HorarioDisponible horario = _repoHorario.GetById(horarioId);

            if (horario == null)
            {
                throw new ReservaException("El horario no existe");
            }

            if (!horario.Activo)
            {
                throw new ReservaException("El horario no está activo");
            }

            // NUEVO: obtener el servicio asociado al horario
            Servicio servicio = _repoServicio.GetServicioPorId(
                horario.ServicioId);

            if (servicio == null)
            {
                throw new ReservaException("El servicio no existe");
            }

            // NUEVO: validar servicio activo
            if (!servicio.Activo)
            {
                throw new ReservaException("El servicio no está activo");
            }

            // NUEVO: validar negocio asociado
            if (servicio.Negocio == null)
            {
                throw new ReservaException("El negocio no existe");
            }

            // NUEVO: validar negocio activo
            if (!servicio.Negocio.Activo)
            {
                throw new ReservaException("El negocio no está activo");
            }

            if (fecha == default)
            {
                throw new ReservaException("La fecha es obligatoria");
            }

            if (fecha.DayOfWeek != horario.DiaSemana)
            {
                throw new ReservaException(
                    "La fecha no corresponde al día del horario"
                );
            }

            DateTime inicioReserva = fecha.Date.Add(horario.HoraInicio);

            if (inicioReserva <= DateTime.Now)
            {
                throw new ReservaException(
                    "No se puede reservar un horario que ya comenzó"
                );
            }

            bool existeReserva = _repoReserva.ExisteReserva(
                usuarioId, horarioId, fecha);

            if (existeReserva)
            {
                throw new ReservaException(
                    "Ya posee una reserva para este horario"
                );
            }

            int reservasActuales = _repoReserva.ContarReservas(
                horarioId, fecha);

            if (reservasActuales >= horario.CupoMaximo)
            {
                throw new ReservaException(
                    "No hay cupos disponibles"
                );
            }

            Reserva reserva = new Reserva
            {
                UsuarioId = usuarioId,
                HorarioDisponibleId = horarioId,
                Fecha = fecha.Date,
                Estado = EstadoReserva.Confirmada
            };

            _repoReserva.Add(reserva);
        }
    }
}