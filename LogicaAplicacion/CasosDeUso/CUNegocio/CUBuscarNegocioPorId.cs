using System;
using System.Collections.Generic;
using System.Text;
using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUNegocio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUNegocio
{
    public class CUBuscarNegocioPorId : ICUBuscarNegocioPorId
    {
        private IRepositorioNegocio _repoNegocio;

        public CUBuscarNegocioPorId(IRepositorioNegocio repoNegocio)
        {
            _repoNegocio = repoNegocio;
        }

        public DTONegocio Ejecutar(int id)
        {
            Negocio negocio = _repoNegocio.GetById(id);

            if (negocio == null)
            {
                throw new NegocioException(
                    "El negocio no existe");
            }

            return new DTONegocio
            {
                Id = negocio.Id,
                Nombre = negocio.Nombre,
                Rubro = negocio.Rubro,
                Direccion = negocio.Direccion,
                Activo = negocio.Activo
            };
        }
    }
}