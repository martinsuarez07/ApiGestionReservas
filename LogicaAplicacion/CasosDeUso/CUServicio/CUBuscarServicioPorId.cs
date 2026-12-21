using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUServicio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUServicio
{
    public class CUBuscarServicioPorId : ICUBuscarServicioPorId
    {
        private IRepositorioServicio _repoServicio;

        public CUBuscarServicioPorId(
            IRepositorioServicio repoServicio)
        {
            _repoServicio = repoServicio;
        }

        public DTOServicio Ejecutar(int id)
        {
            Servicio servicio = _repoServicio.GetServicioPorId(id);

            if (servicio == null)
                throw new NegocioException(
                    "El servicio no existe");

            return new DTOServicio
            {
                Id = servicio.Id,
                Nombre = servicio.Nombre,
                DuracionMinutos = servicio.DuracionMinutos,
                CupoMaximo = servicio.CupoMaximo,
                Activo = servicio.Activo,
                NegocioId = servicio.NegocioId,
                NombreNegocio = servicio.Negocio.Nombre
            };
        }
    }
}