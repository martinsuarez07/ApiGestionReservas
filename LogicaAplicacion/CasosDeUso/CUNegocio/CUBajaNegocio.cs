using System;
using System.Collections.Generic;
using System.Text;
using LogicaAplicacion.ICasosDeUso.ICUNegocio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUNegocio
{
    public class CUBajaNegocio : ICUBajaNegocio
    {
        private IRepositorioNegocio _repoNegocio;

        public CUBajaNegocio(IRepositorioNegocio repoNegocio)
        {
            _repoNegocio = repoNegocio;
        }

        public void Ejecutar(int id)
        {
            Negocio negocio = _repoNegocio.GetById(id);

            if (negocio == null)
            {
                throw new NegocioException("El negocio no existe");
            }

            if (!negocio.Activo)
            {
                throw new NegocioException(
                    "El negocio ya se encuentra inactivo");
            }

            negocio.Activo = false;

            _repoNegocio.Update(negocio);
        }
    }
}