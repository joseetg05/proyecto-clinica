using System.Text.Json.Serialization;

namespace ProyectoClinicaWeb.Models
{
    //Representa un documento de la colección "medicos" en Mongo
    public class Medico
    {
        [JsonPropertyName("codigo")]
        public string Codigo { get; set; } = string.Empty;

        [JsonPropertyName("identificacion")]
        public string Identificacion { get; set; } = string.Empty;

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("apellido1")]
        public string Apellido1 { get; set; } = string.Empty;

        [JsonPropertyName("apellido2")]
        public string Apellido2 { get; set; } = string.Empty;

        [JsonPropertyName("telefonoPersonal")]
        public string TelefonoPersonal { get; set; } = string.Empty;

        [JsonPropertyName("correoPersonal")]
        public string CorreoPersonal { get; set; } = string.Empty;

        [JsonPropertyName("telefonoClinica")]
        public string TelefonoClinica { get; set; } = string.Empty;

        [JsonPropertyName("correoClinica")]
        public string CorreoClinica { get; set; } = string.Empty;

        // Referencias a especialidades.idEspecialidad
        [JsonPropertyName("especialidades")]
        public List<int> Especialidades { get; set; } = new();

        [JsonIgnore]
        public string NombreCompleto => $"{Nombre} {Apellido1} {Apellido2}".Trim();
    }
}
