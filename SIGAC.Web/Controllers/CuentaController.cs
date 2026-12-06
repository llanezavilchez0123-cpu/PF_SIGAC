using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SIGAC.Web.Interfaces;
using SIGAC.Web.ViewModels;

namespace SIGAC.Web.Controllers
{
    public class CuentaController : Controller
    {
        private readonly IAutenticacionService
            _autenticacionService;

        public CuentaController(
            IAutenticacionService autenticacionService)
        {
            _autenticacionService = autenticacionService;
        }

        // MOSTRAR FORMULARIO DE LOGIN
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        // PROCESAR INICIO DE SESIÓN
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _autenticacionService
                .AutenticarAsync(
                    model.NombreUsuario,
                    model.Clave
                );

            if (usuario == null)
            {
                ModelState.AddModelError("",
                    "Usuario o contraseña incorrectos.");

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.UsuarioId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    usuario.NombreUsuario),

                new Claim(
                    ClaimTypes.Role,
                    usuario.NombreRol)
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identidad);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false
                }
            );

            return RedirectToAction("Index", "Home");
        }

        // CERRAR SESIÓN
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarSesion()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        // ACCESO DENEGADO
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return StatusCode(403,
                "No tienes permisos para acceder a esta sección.");
        }
    }
}