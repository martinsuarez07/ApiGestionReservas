using System;
using System.Collections.Generic;
using System.Text;
using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUNegocio;
using LogicaNegocio.IRepositorio;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAplicacion.CasosDeUso.CUNegocio
{
    public class CUListarNegocios : ICUListarNegocios
    {
        private IRepositorioNegocio _repoNegocio;

        public CUListarNegocios(IRepositorioNegocio repoNegocio)
        {
            _repoNegocio = repoNegocio;
        }

        public IEnumerable<DTONegocio> Ejecutar()
        {
            return _repoNegocio.GetAll()
                .Select(n => new DTONegocio
                {
                    Id = n.Id,
                    Nombre = n.Nombre,
                    Rubro = n.Rubro,
                    Direccion = n.Direccion,
                    Activo = n.Activo
                }).ToList();
        }
    }
}