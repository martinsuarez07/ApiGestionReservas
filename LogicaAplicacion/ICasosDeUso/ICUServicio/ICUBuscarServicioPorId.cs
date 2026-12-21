using System;
using System.Collections.Generic;
using System.Text;
using DTOs.DataTransferObject;

namespace LogicaAplicacion.ICasosDeUso.ICUServicio
{
    public interface ICUBuscarServicioPorId
    {
        DTOServicio Ejecutar(int id);
    }
}