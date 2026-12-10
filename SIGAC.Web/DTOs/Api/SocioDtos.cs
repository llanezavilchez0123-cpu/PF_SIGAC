using System.ComponentModel.DataAnnotations;

namespace SIGAC.Web.DTOs.Api
{
    public class SocioRegistroDto
    {
        [Required(ErrorMessage = "Ingrese el documento.")]
        [StringLength(20)]
        public string Documento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese los nombres.")]
        [StringLength(120)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese los apellidos.")]
        [StringLength(120)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Telefono { get; set; }
    }

    public class SocioEdicionDto : SocioRegistroDto
    {
        [Range(1, int.MaxValue)]
        public int SocioId { get; set; }
        public bool Activo { get; set; }
    }

    public class SocioRespuestaDto
    {
        public int SocioId { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public bool Activo { get; set; }
    }
}
