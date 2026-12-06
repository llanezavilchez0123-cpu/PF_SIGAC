namespace SIGAC.Web.Models
{
    public class Socio
    {
        public int SocioId { get; set; }

        public int AsociacionId { get; set; }

        public string Documento { get; set; } = string.Empty;

        public string Nombres { get; set; } = string.Empty;

        public string Apellidos { get; set; } = string.Empty;

        public string? Telefono { get; set; }

        public bool Activo { get; set; } = true;
    }
}