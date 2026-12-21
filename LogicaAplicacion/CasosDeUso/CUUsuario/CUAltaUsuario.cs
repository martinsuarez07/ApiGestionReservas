using DTOs.DataTransferObject;
using LogicaAplicacion.ICasosDeUso.ICUUsuario;
using LogicaNegocio.Entidades;
using LogicaNegocio.Enumerados;
using LogicaNegocio.Excepciones.LogicaNegocio.Excepciones;
using LogicaNegocio.IRepositorio;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LogicaAplicacion.CasosDeUso.CUUsuario
{
    public class CUAltaUsuario : ICUAltaUsuario
    {
        private IRepositorioUsuario _repoUsuario;

        public CUAltaUsuario(IRepositorioUsuario repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }

        public void Ejecutar(DTOAltaUsuario dto)
        {
            if (dto == null)
                throw new UsuarioException("Los datos son obligatorios");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new UsuarioException("El nombre es obligatorio");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new UsuarioException("El email es obligatorio");

            if (!new EmailAddressAttribute().IsValid(dto.Email))
                throw new UsuarioException("El formato del email no es válido");

            if (_repoUsuario.ExisteEmail(dto.Email))
                throw new UsuarioException("Ya existe un usuario con ese email");

            if (string.IsNullOrWhiteSpace(dto.Password))
                throw new UsuarioException("La contraseña es obligatoria");

            if (dto.Password.Length < 8)
                throw new UsuarioException("La contraseña debe tener al menos 8 caracteres");

            if (!Enum.IsDefined(typeof(RolUsuario), dto.Rol))
                throw new UsuarioException("El rol ingresado no es válido");

            Usuario usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                Rol = (RolUsuario)dto.Rol,
                Activo = true
            };

            PasswordHasher<Usuario> hasher = new PasswordHasher<Usuario>();

            usuario.PasswordHash = hasher.HashPassword(usuario, dto.Password);

            _repoUsuario.Add(usuario);
        }
    }
}