using LogicaAplicacion.ICasosDeUso.ICUServicio;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;

namespace LogicaAplicacion.CasosDeUso.CUServicio
{
    public class CUBajaServicio : ICUBajaServicio
    {
        private IRepositorioServicio _repoServicio;

        public CUBajaServicio(IRepositorioServicio repoServicio)
        {
            _repoServicio = repoServicio;
        }

        public void Ejecutar(int id)
        {
            Servicio servicio = _repoServicio.GetById(id);

            if (servicio == null)
                throw new NegocioException(
                    "El servicio no existe");

            if (!servicio.Activo)
                throw new NegocioException(
                    "El servicio ya se encuentra inactivo");

            servicio.Activo = false;

            _repoServicio.Update(servicio);
        }
    }
}