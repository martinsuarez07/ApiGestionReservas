using LogicaNegocio.Entidades;
using System.Collections.Generic;

namespace LogicaNegocio.IRepositorio
{
    public interface IRepositorioServicio : IRepositorio<Servicio>
    {
        void Add(Servicio servicio);
        Servicio GetById(int id);
        IEnumerable<Servicio> GetAll();
        void Update(Servicio servicio);
        void Remove(int id);

        IEnumerable<Servicio> GetServiciosActivos();

        IEnumerable<Servicio> GetServicios();

        Servicio GetServicioPorId(int id);

        IEnumerable<Servicio> GetServiciosPorNegocio(int negocioId);
    }
}