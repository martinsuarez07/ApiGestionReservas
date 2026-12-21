using LogicaAccesoDatos;
using LogicaNegocio.Entidades;
using LogicaNegocio.IRepositorio;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LogicaAccesoADatos.Repositorios
{
    public class RepositorioServicio
        : Repositorio<Servicio>, IRepositorioServicio
    {
        public RepositorioServicio(ApplicationDbContext context)
            : base(context)
        {
        }

        public IEnumerable<Servicio> GetServiciosActivos()
        {
            return _context.Servicios
                .Where(s => s.Activo)
                .ToList();
        }

        public IEnumerable<Servicio> GetServicios()
        {
            return _context.Servicios
                .Include(s => s.Negocio)
                .OrderBy(s => s.Nombre)
                .ToList();
        }

        public Servicio GetServicioPorId(int id)
        {
            return _context.Servicios
                .Include(s => s.Negocio)
                .FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Servicio> GetServiciosPorNegocio(int negocioId)
        {
            return _context.Servicios
                .Include(s => s.Negocio)
                .Where(s => s.NegocioId == negocioId)
                .OrderBy(s => s.Nombre)
                .ToList();
        }
    }
}