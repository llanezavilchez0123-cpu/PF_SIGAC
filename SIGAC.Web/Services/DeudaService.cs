using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SIGAC.Web.Interfaces;
using SIGAC.Web.DTOs;

namespace SIGAC.Web.Services
{
    public class DeudaService : IDeudaService
    {
        private readonly IDeudaRepository _deudaRepository;

        // INYECCIÓN DE DEPENDENCIAS
        public DeudaService(IDeudaRepository deudaRepository)
        {
            _deudaRepository = deudaRepository;
        }

        // GENERAR DEUDA INDIVIDUAL
        public async Task<int> GenerarIndividualAsync(
            int puestoId,
            IReadOnlyCollection<int> conceptoIds,
            int usuarioId)
        {
            if (puestoId <= 0)
            {
                throw new ArgumentException(
                    "Seleccione un puesto comercial.");
            }

            var conceptos = ValidarConceptos(conceptoIds);

            ValidarUsuario(usuarioId);

            return await _deudaRepository.GenerarIndividualAsync(
                puestoId,
                conceptos,
                usuarioId);
        }

        // GENERAR DEUDAS MASIVAS
        public async Task<int> GenerarMasivaAsync(
            IReadOnlyCollection<int> conceptoIds,
            int usuarioId)
        {
            var conceptos = ValidarConceptos(conceptoIds);

            ValidarUsuario(usuarioId);

            return await _deudaRepository.GenerarMasivaAsync(
                conceptos,
                usuarioId);
        }

        // VALIDAR CONCEPTOS DE COBRO
        private static int[] ValidarConceptos(
            IReadOnlyCollection<int> conceptoIds)
        {
            if (conceptoIds == null || conceptoIds.Count == 0)
            {
                throw new ArgumentException(
                    "Seleccione al menos un concepto de cobro.");
            }

            var conceptos = conceptoIds.Distinct().ToArray();

            if (conceptos.Length > 100 ||
                conceptos.Any(id => id <= 0))
            {
                throw new ArgumentException(
                    "La selección de conceptos no es válida.");
            }

            return conceptos;
        }

        // VALIDAR IDENTIFICADOR DEL USUARIO
        private static void ValidarUsuario(int usuarioId)
        {
            if (usuarioId <= 0)
            {
                throw new ArgumentException(
                    "El usuario no es válido.");
            }
        }
        // CONSULTAR DEUDAS
        public async Task<List<DeudaListadoDto>> ListarAsync(
            string? busqueda = null,
            string? estado = null)
        {
            busqueda = string.IsNullOrWhiteSpace(busqueda)
                ? null
                : busqueda.Trim();

            if (busqueda != null && busqueda.Length > 250)
            {
                throw new ArgumentException(
                    "La búsqueda no puede superar los 250 caracteres.");
            }

            estado = string.IsNullOrWhiteSpace(estado)
                ? null
                : estado.Trim().ToUpperInvariant();

            if (estado != null &&
                estado != "PENDIENTE" &&
                estado != "PAGADO")
            {
                throw new ArgumentException(
                    "El estado seleccionado no es válido.");
            }

            return await _deudaRepository.ListarAsync(
                busqueda,
                estado);
        }
    }
}