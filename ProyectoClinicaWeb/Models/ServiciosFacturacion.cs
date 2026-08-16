using System.Text.Json.Serialization;

namespace ProyectoClinicaWeb.Models
{
    // Representa una fila de la tabla "Servicios" en SQL 
    public class Servicio
    {
        [JsonPropertyName("idServicio")]
        public int IdServicio { get; set; }

        [JsonPropertyName("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [JsonPropertyName("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [JsonPropertyName("precio")]
        public decimal Precio { get; set; }

        [JsonPropertyName("activo")]
        public bool Activo { get; set; } = true;
    }

    // Representa una fila de la tabla "Facturas" en SQL 
    // Impuesto y Total NO se calculan aquí
    // solo se muestran los valores que ya vienen calculados desde el socket.
    public class Factura
    {
        [JsonPropertyName("idFactura")]
        public int? IdFactura { get; set; }

        [JsonPropertyName("idCita")]
        public int IdCita { get; set; }

        [JsonPropertyName("identificacionPaciente")]
        public string IdentificacionPaciente { get; set; } = string.Empty;

        [JsonPropertyName("subtotal")]
        public decimal Subtotal { get; set; }

        [JsonPropertyName("impuesto")]
        public decimal Impuesto { get; set; }

        [JsonPropertyName("total")]
        public decimal Total { get; set; }

        // "Pendiente", "Pagada" o "Anulada"
        [JsonPropertyName("estado")]
        public string Estado { get; set; } = "Pendiente";

        [JsonPropertyName("metodoPago")]
        public string? MetodoPago { get; set; }
    }

    // Representa una fila de la tabla "DetalleFactura" en SQL Server
    public class DetalleFactura
    {
        [JsonPropertyName("idDetalle")]
        public int? IdDetalle { get; set; }

        [JsonPropertyName("idFactura")]
        public int IdFactura { get; set; }

        [JsonPropertyName("idServicio")]
        public int IdServicio { get; set; }

        [JsonPropertyName("cantidad")]
        public int Cantidad { get; set; }

        [JsonPropertyName("precioUnitario")]
        public decimal PrecioUnitario { get; set; }

        // solo para mostrar en pantalla,
        // el valor real que se guarda siempre viene de la base de datos
        [JsonIgnore]
        public decimal SubtotalLinea => Cantidad * PrecioUnitario;
    }
}