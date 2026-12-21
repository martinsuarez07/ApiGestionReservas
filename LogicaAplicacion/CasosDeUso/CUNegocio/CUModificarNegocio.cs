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
    public class CUModificarNegocio : ICUModificarNegocio
    {
        private IRepositorioNegocio _repoNegocio;

        public CUModificarNegocio(IRepositorioNegocio repoNegocio)
        {
            _repoNegocio = repoNegocio;
        }

        public void Ejecutar(DTOModificarNegocio dto)
        {
            if (dto == null)
            {
                throw new NegocioException(
                    "Los datos del negocio son obligatorios");
            }

            Negocio negocio = _repoNegocio.GetById(dto.Id);

            if (negocio == null)
            {
                throw new NegocioException("El negocio no existe");
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                throw new NegocioException("El nombre es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(dto.Rubro))
            {
                throw new NegocioException("El rubro es obligatorio");
            }

            if (string.IsNullOrWhiteSpace(dto.Direccion))
            {
                throw new NegocioException("La dirección es obligatoria");
            }

            negocio.Nombre = dto.Nombre.Trim();
            negocio.Rubro = dto.Rubro.Trim();
            negocio.Direccion = dto.Direccion.Trim();

            _repoNegocio.Update(negocio);
        }
    }
}