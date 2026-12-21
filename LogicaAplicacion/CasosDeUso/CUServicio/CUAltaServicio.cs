using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUServicio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUServicio
{
    public class CUAltaServicio : ICUAltaServicio
    {
        private IRepositorioServicio _repoServicio;
        private IRepositorioNegocio _repoNegocio;

        public CUAltaServicio(
            IRepositorioServicio repoServicio,
            IRepositorioNegocio repoNegocio)
        {
            _repoServicio = repoServicio;
            _repoNegocio = repoNegocio;
        }

        public void Ejecutar(DTOAltaServicio dto)
        {
            if (dto == null)
                throw new NegocioException(
                    "Los datos del servicio son obligatorios");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new NegocioException(
                    "El nombre del servicio es obligatorio");

            if (dto.DuracionMinutos <= 0)
                throw new NegocioException(
                    "La duración debe ser mayor a cero");

            if (dto.CupoMaximo <= 0)
                throw new NegocioException(
                    "El cupo máximo debe ser mayor a cero");

            Negocio negocio = _repoNegocio.GetById(dto.NegocioId);

            if (negocio == null)
                throw new NegocioException(
                    "El negocio no existe");

            if (!negocio.Activo)
                throw new NegocioException(
                    "El negocio no se encuentra activo");

            Servicio servicio = new Servicio
            {
                Nombre = dto.Nombre.Trim(),
                DuracionMinutos = dto.DuracionMinutos,
                CupoMaximo = dto.CupoMaximo,
                NegocioId = dto.NegocioId,
                Activo = true
            };

            _repoServicio.Add(servicio);
        }
    }
}