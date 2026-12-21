using System;
using System.Collections.Generic;
using System.Text;
using DTOs.DataTransferObject;

namespace LogicaAplicacion.ICasosDeUso.ICUNegocio
{
    public interface ICUModificarNegocio
    {
        void Ejecutar(DTOModificarNegocio dto);
    }
}