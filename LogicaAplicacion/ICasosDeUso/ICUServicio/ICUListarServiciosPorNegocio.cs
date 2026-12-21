using System;
using System.Collections.Generic;
using System.Text;

using DTOs.DataTransferObject;
using System.Collections.Generic;

namespace LogicaAplicacion.ICasosDeUso.ICUServicio
{
    public interface ICUListarServiciosPorNegocio
    {
        IEnumerable<DTOServicio> Ejecutar(int negocioId);
    }
}