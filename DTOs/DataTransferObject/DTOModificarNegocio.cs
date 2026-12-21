using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.DataTransferObject
{
    public class DTOModificarNegocio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Rubro { get; set; }
        public string Direccion { get; set; }
    }
}