using System.Text.Json.Serialization;

namespace ProyectoClinicaWeb.Models
{
    // Representa la colección "horarios" en Mongo
    // Cada uno es un campo de 30 minutos de disponibilidad de un médico.
    public class Horario
    {

        [JsonPropertyName("idHorario")]
        public int IdHorario { get; set; }

        [JsonPropertyName("codigoMedico")]
        public string CodigoMedico { get; set; } = string.Empty;

        // Se maneja como string ("YYYY-MM-DD") para que coincida exactament
        [JsonPropertyName("fecha")]
        public string Fecha { get; set; } = string.Empty;

        [JsonPropertyName("horaInicio")]
        public string HoraInicio { get; set; } = string.Empty;

        [JsonPropertyName("horaFin")]
        public string HoraFin { get; set; } = string.Empty;

        [JsonPropertyName("disponible")]
        public bool Disponible { get; set; }
    }
}
