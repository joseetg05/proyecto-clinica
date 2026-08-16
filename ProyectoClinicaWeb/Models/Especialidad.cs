using System.Text.Json.Serialization;

namespace ProyectoClinicaWeb.Models
{
    public class Especialidad
    {
        [JsonPropertyName("idEspecialidad")]
        public int IdEspecialidad { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;
    }
}
