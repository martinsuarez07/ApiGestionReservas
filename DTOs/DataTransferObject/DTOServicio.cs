using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs.DataTransferObject
{
    public class DTOServicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int DuracionMinutos { get; set; }
        public int CupoMaximo { get; set; }
        public bool Activo { get; set; }
        public int NegocioId { get; set; }
        public string NombreNegocio { get; set; }
    }
}