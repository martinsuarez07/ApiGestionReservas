using LogicaAplicacion.ICasosDeUso.ICUReserva;
using LogicaNegocio.Entidades;
using LogicaNegocio.Enumerados;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUReserva
{
    public class CUMarcarNoAsistio : ICUMarcarNoAsistio
    {
        private IRepositorioReserva _repoReserva;
        private IRepositorioHorarioDisponible _repoHorario;

        public CUMarcarNoAsistio(
            IRepositorioReserva repoReserva,
            IRepositorioHorarioDisponible repoHorario)
        {
            _repoReserva = repoReserva;
            _repoHorario = repoHorario;
        }

        public void Ejecutar(int reservaId)
        {
            Reserva reserva = _repoReserva.GetById(reservaId);

            if (reserva == null)
            {
                throw new ReservaException("La reserva no existe");
            }

            if (reserva.Estado != EstadoReserva.Confirmada)
            {
                throw new ReservaException(
                    "Solo se puede marcar falta en reservas confirmadas");
            }

            HorarioDisponible horario = _repoHorario.GetById(
                reserva.HorarioDisponibleId);

            if (horario == null)
            {
                throw new ReservaException("El horario no existe");
            }

            DateTime finReserva = reserva.Fecha.Date.Add(
                horario.HoraFin);

            if (DateTime.Now < finReserva)
            {
                throw new ReservaException(
                    "No se puede marcar falta antes de que finalice el horario");
            }

            reserva.Estado = EstadoReserva.NoAsistio;

            _repoReserva.Update(reserva);
        }
    }
}