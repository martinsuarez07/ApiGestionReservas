using System;
using System.Collections.Generic;
using System.Text;
using DTOs.DataTransferObject;
using System.Collections.Generic;

namespace LogicaAplicacion.ICasosDeUso.ICUNegocio
{
    public interface ICUListarNegocios
    {
        IEnumerable<DTONegocio> Ejecutar();
    }
}