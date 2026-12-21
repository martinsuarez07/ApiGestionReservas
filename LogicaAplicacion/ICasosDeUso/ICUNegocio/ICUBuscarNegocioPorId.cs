using System;
using System.Collections.Generic;
using DTOs.DataTransferObject;

namespace LogicaAplicacion.ICasosDeUso.ICUNegocio
{
    public interface ICUBuscarNegocioPorId
    {
        DTONegocio Ejecutar(int id);
    }
}