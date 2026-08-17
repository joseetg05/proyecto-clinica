using System.Threading.Tasks;
using ProyectoClinicaWeb.Models;

namespace ProyectoClinicaWeb.Servicios
{
    public interface IServicioClinica
    {
        // --- Cuentas / login ---
        Task<RespuestaSocket> IniciarSesionClienteAsync(string usuario, string contrasena);
        Task<RespuestaSocket> IniciarSesionEmpleadoAsync(string usuario, string contrasena);
        Task<RespuestaSocket> RegistrarClienteAsync(object datosCliente);

        // --- Médicos y especialidades ---
        Task<RespuestaSocket> ListarEspecialidadesAsync();  
        Task<RespuestaSocket> ListarMedicosAsync();
        Task<RespuestaSocket> BuscarMedicosAsync(object filtros);

        // --- Horarios y citas ---
        Task<RespuestaSocket> HorariosDisponiblesAsync(string codigoMedico, string? fecha);
        Task<RespuestaSocket> ListarCitasAsync(object filtros);
        Task<RespuestaSocket> ReservarCitaAsync(object datosCita);
        Task<RespuestaSocket> CancelarCitaAsync(int idCita);
        Task<RespuestaSocket> ReprogramarCitaAsync(int idCita, int idHorario);

        // --- Facturación ---
        Task<RespuestaSocket> ListarServiciosAsync();
        Task<RespuestaSocket> GenerarFacturaAsync(int idCita, object lineas);
        Task<RespuestaSocket> ObtenerFacturaAsync(int idCita);
        Task<RespuestaSocket> RegistrarPagoAsync(int idCita, string metodoPago);
    }
}
