using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUServicio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUServicio
{
    public class CUModificarServicio : ICUModificarServicio
    {
        private IRepositorioServicio _repoServicio;

        public CUModificarServicio(
            IRepositorioServicio repoServicio)
        {
            _repoServicio = repoServicio;
        }

        public void Ejecutar(DTOModificarServicio dto)
        {
            if (dto == null)
                throw new NegocioException(
                    "Los datos del servicio son obligatorios");

            Servicio servicio = _repoServicio.GetServicioPorId(dto.Id);

            if (servicio == null)
                throw new NegocioException(
                    "El servicio no existe");

            if (!servicio.Activo)
                throw new NegocioException(
                    "El servicio no se encuentra activo");

            if (!servicio.Negocio.Activo)
                throw new NegocioException(
                    "El negocio no se encuentra activo");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new NegocioException(
                    "El nombre del servicio es obligatorio");

            if (dto.DuracionMinutos <= 0)
                throw new NegocioException(
                    "La duración debe ser mayor a cero");

            if (dto.CupoMaximo <= 0)
                throw new NegocioException(
                    "El cupo máximo debe ser mayor a cero");

            servicio.Nombre = dto.Nombre.Trim();
            servicio.DuracionMinutos = dto.DuracionMinutos;
            servicio.CupoMaximo = dto.CupoMaximo;

            _repoServicio.Update(servicio);
        }
    }
}