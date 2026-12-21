using System;
using System.Collections.Generic;
using System.Text;

using DTOs.DataTransferObject;

namespace LogicaAplicacion.ICasosDeUso.ICUServicio
{
    public interface ICUModificarServicio
    {
        void Ejecutar(DTOModificarServicio dto);
    }
}