using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUServicio;
using LogicaNegocio.IRepositorio;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosDeUso.CUServicio
{
    public class CUListarServicios : ICUListarServicios
    {
        private IRepositorioServicio _repoServicio;

        public CUListarServicios(IRepositorioServicio repoServicio)
        {
            _repoServicio = repoServicio;
        }

        public IEnumerable<DTOServicio> Ejecutar()
        {
            return _repoServicio.GetServicios()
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