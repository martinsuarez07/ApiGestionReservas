using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUNegocio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUNegocio
{
    public class CUAltaNegocio : ICUAltaNegocio
    {
        private IRepositorioNegocio _repoNegocio;

        public CUAltaNegocio(IRepositorioNegocio repoNegocio)
        {
            _repoNegocio = repoNegocio;
        }

        public void Ejecutar(DTOAltaNegocio dto)
        {
            if (dto == null)
            {
                throw new NegocioException(
                    "Los datos del negocio son obligatorios");
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                throw new NegocioException(
                    "El nombre es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(dto.Rubro))
            {
                throw new NegocioException(
                    "El rubro es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(dto.Direccion))
            {
                throw new NegocioException(
                    "La dirección es obligatoria");
            }

            Negocio negocio = new Negocio
            {
                Nombre = dto.Nombre.Trim(),
                Rubro = dto.Rubro.Trim(),
                Direccion = dto.Direccion.Trim(),
                Activo = true
            };

            _repoNegocio.Add(negocio);
        }
    }
}