using System;
using System.Collections.Generic;
using System.Text;
namespace DTOs.DataTransferObject
{
    public class DTOAltaServicio
    {
        public string Nombre { get; set; }
        public int DuracionMinutos { get; set; }
        public int CupoMaximo { get; set; }
        public int NegocioId { get; set; }
    }
}