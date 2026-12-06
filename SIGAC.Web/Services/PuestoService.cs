using SIGAC.Web.DTOs;
using SIGAC.Web.Interfaces;
using SIGAC.Web.Models;

namespace SIGAC.Web.Services
{
    public class PuestoService : IPuestoService
    {
        private readonly IPuestoRepository _puestoRepository;

        public PuestoService(IPuestoRepository puestoRepository)
        {
            _puestoRepository = puestoRepository;
        }

        public async Task<List<PuestoListadoDto>> ListarAsync()
        {
            return await _puestoRepository.ListarAsync();
        }

        public async Task<List<PropietarioOpcionDto>>
            ListarPropietariosAsync()
        {
            return await _puestoRepository.ListarPropietariosAsync();
        }

        public async Task<PuestoListadoDto?> ObtenerPorIdAsync(int id)
        {
            return await _puestoRepository.ObtenerPorIdAsync(id);
        }

        public async Task<bool> RegistrarAsync(Puesto puesto)
        {
            ValidarPuesto(puesto);

            return await _puestoRepository.RegistrarAsync(puesto);
        }

        public async Task<bool> EditarAsync(Puesto puesto)
        {
            if (puesto.PuestoId <= 0)
            {
                throw new ArgumentException(
                    "El identificador del puesto no es válido.");
            }

            ValidarPuesto(puesto);

            return await _puestoRepository.EditarAsync(puesto);
        }

        private void ValidarPuesto(Puesto puesto)
        {
            puesto.Codigo = puesto.Codigo.Trim().ToUpperInvariant();
            puesto.Descripcion = puesto.Descripcion?.Trim();

            if (puesto.PropietarioId <= 0)
            {
                throw new ArgumentException(
                    "Seleccione un propietario.");
            }

            if (string.IsNullOrWhiteSpace(puesto.Codigo))
            {
                throw new ArgumentException(
                    "Ingrese el código del puesto.");
            }

            if (puesto.Codigo.Length > 20 ||
                (puesto.Descripcion?.Length ?? 0) > 150)
            {
                throw new ArgumentException(
                    "Se superó la longitud permitida.");
            }
        }
    }
}