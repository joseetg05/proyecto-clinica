using System.Text.Json.Serialization;

namespace ProyectoClinicaWeb.Models
{
    //Representa una fila de la tabla "citas" en sqlserver
    public class Cita
    {
        [JsonPropertyName("idCita")]
        public int? IdCita { get; set; }

        [JsonPropertyName("identificacionPaciente")]
        public string IdentificacionPaciente { get; set; } = string.Empty;

        [JsonPropertyName("codigoMedico")]
        public string CodigoMedico { get; set; } = string.Empty;

        [JsonPropertyName("idHorario")]
        public int IdHorario { get; set; }

        [JsonPropertyName("fecha")]
        public string Fecha { get; set; } = string.Empty;

        [JsonPropertyName("hora")]
        public string Hora { get; set; } = string.Empty;

        // "Reservada", "Cancelada" o "Completada"
        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "Reservada";
    
    }
}
