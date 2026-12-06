using Microsoft.AspNetCore.Identity;
using SIGAC.Web.DTOs;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Services
{
    public class AutenticacionService : IAutenticacionService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public AutenticacionService(
            IUsuarioRepository usuarioRepository,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UsuarioSesionDto?> AutenticarAsync(
            string nombreUsuario,
            string clave)
        {
            var acceso = await _usuarioRepository
                .ObtenerPorNombreAsync(nombreUsuario.Trim());

            if (acceso == null || !acceso.Usuario.Activo)
            {
                return null;
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                acceso.Usuario,
                acceso.Usuario.ClaveHash,
                clave
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return new UsuarioSesionDto
            {
                UsuarioId = acceso.Usuario.UsuarioId,
                NombreUsuario = acceso.Usuario.NombreUsuario,
                NombreRol = acceso.NombreRol
            };
        }
    }
}