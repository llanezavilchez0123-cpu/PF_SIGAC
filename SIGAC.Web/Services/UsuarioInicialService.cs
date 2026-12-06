using Microsoft.AspNetCore.Identity;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Services
{
    public class UsuarioInicialService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IConfiguration _configuration;

        public UsuarioInicialService(
            IUsuarioRepository usuarioRepository,
            IPasswordHasher<Usuario> passwordHasher,
            IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        // INICIALIZAR USUARIOS
        public async Task InicializarAsync()
        {
            await CrearUsuarioAsync(
                "admin",
                _configuration["UsuariosIniciales:AdminClave"],
                "Administrador"
            );

            await CrearUsuarioAsync(
                "cajero",
                _configuration["UsuariosIniciales:CajeroClave"],
                "Cajero"
            );
        }

        // CREAR USUARIO SI NO EXISTE
        private async Task CrearUsuarioAsync(
            string nombreUsuario,
            string? clave,
            string nombreRol)
        {
            if (string.IsNullOrEmpty(clave))
            {
                return;
            }

            var existente = await _usuarioRepository
                .ObtenerPorNombreAsync(nombreUsuario);

            if (existente != null)
            {
                return;
            }

            if (clave.Length < 15)
            {
                throw new InvalidOperationException(
                    "La contraseña inicial debe tener al menos 15 caracteres.");
            }

            var usuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                Activo = true
            };

            string claveHash =
                _passwordHasher.HashPassword(usuario, clave);

            bool creado = await _usuarioRepository
                .CrearSiNoExisteAsync(
                    nombreUsuario,
                    claveHash,
                    nombreRol
                );

            if (!creado &&
                await _usuarioRepository
                    .ObtenerPorNombreAsync(nombreUsuario) == null)
            {
                throw new InvalidOperationException(
                    "No se pudo crear el usuario inicial.");
            }
        }
    }
}