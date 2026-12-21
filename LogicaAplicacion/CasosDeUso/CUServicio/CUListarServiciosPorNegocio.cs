using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUServicio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosDeUso.CUServicio
{
    public class CUListarServiciosPorNegocio
        : ICUListarServiciosPorNegocio
    {
        private IRepositorioServicio _repoServicio;
        private IRepositorioNegocio _repoNegocio;

        public CUListarServiciosPorNegocio(
            IRepositorioServicio repoServicio,
            IRepositorioNegocio repoNegocio)
        {
            _repoServicio = repoServicio;
            _repoNegocio = repoNegocio;
        }

        public IEnumerable<DTOServicio> Ejecutar(int negocioId)
        {
            Negocio negocio = _repoNegocio.GetById(negocioId);

            if (negocio == null)
                throw new NegocioException(
                    "El negocio no existe");

            return _repoServicio.GetServiciosPorNegocio(negocioId)
                .Select(s => new DTOServicio
                {
                    Id = s.Id,
                    Nombre = s.Nombre,
                    DuracionMinutos = s.DuracionMinutos,
                    CupoMaximo = s.CupoMaximo,
                    Activo = s.Activo,
                    NegocioId = s.NegocioId,
                    NombreNegocio = s.Negocio.Nombre
                })
                .ToList();
        }
    }
}