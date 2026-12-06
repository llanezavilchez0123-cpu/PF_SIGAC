using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Services
{
    public class SocioService : ISocioService
    {
        private readonly ISocioRepository _socioRepository;

        public SocioService(ISocioRepository socioRepository)
        {
            _socioRepository = socioRepository;
        }

        public async Task<List<Socio>> ListarAsync()
        {
            return await _socioRepository.ListarAsync();
        }

        public async Task<Socio?> ObtenerPorIdAsync(int id)
        {
            return await _socioRepository.ObtenerPorIdAsync(id);
        }

        public async Task<bool> RegistrarAsync(Socio socio)
        {
            ValidarSocio(socio);

            return await _socioRepository.RegistrarAsync(socio);
        }

        public async Task<bool> EditarAsync(Socio socio)
        {
            if (socio.SocioId <= 0)
            {
                throw new ArgumentException(
                    "El identificador del socio no es válido.");
            }

            ValidarSocio(socio);

            return await _socioRepository.EditarAsync(socio);
        }

        private void ValidarSocio(Socio socio)
        {
            socio.Documento = socio.Documento.Trim();
            socio.Nombres = socio.Nombres.Trim();
            socio.Apellidos = socio.Apellidos.Trim();
            socio.Telefono = socio.Telefono?.Trim();

            if (string.IsNullOrWhiteSpace(socio.Documento) ||
                string.IsNullOrWhiteSpace(socio.Nombres) ||
                string.IsNullOrWhiteSpace(socio.Apellidos))
            {
                throw new ArgumentException(
                    "Complete todos los campos obligatorios.");
            }

            if (socio.Documento.Length > 20 ||
                socio.Nombres.Length > 120 ||
                socio.Apellidos.Length > 120 ||
                (socio.Telefono?.Length ?? 0) > 20)
            {
                throw new ArgumentException(
                    "Se superó la longitud permitida.");
            }
        }
    }
}