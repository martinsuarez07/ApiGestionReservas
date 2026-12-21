using System;
using System.Collections.Generic;
using System.Text;

using DTOs.DataTransferObject;

namespace LogicaAplicacion.ICasosDeUso.ICUServicio
{
    public interface ICUAltaServicio
    {
        void Ejecutar(DTOAltaServicio dto);
    }
}