using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.DTOs.Api
{
    public class PuestoRegistroDto
    {
        [Required(ErrorMessage = "Ingrese el código.")]
        [StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Descripcion { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un propietario.")]
        public int PropietarioId { get; set; }
    }

    public class PuestoEdicionDto : PuestoRegistroDto
    {
        [Range(1, int.MaxValue)]
        public int PuestoId { get; set; }
        public bool Activo { get; set; }
    }

    public class PuestoRespuestaDto
    {
        public int PuestoId { get; set; }
        public int PropietarioId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string NombrePropietario { get; set; } = string.Empty;
        public string TipoPropietario { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
