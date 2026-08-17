using ProyectoClinicaWeb.Models;

namespace ProyectoClinicaWeb.Servicios
{
    // traduce cada método de la interfaz a una acción
    public class ServicioClinicaReal : IServicioClinica
    {
        private readonly ClienteSocket _socket;

       
        public ServicioClinicaReal(IConfiguration configuracion)
        {
            var host = configuracion["Socket:Host"] ?? "localhost";
            var puerto = int.Parse(configuracion["Socket:Puerto"] ?? "8000");
            _socket = new ClienteSocket(host, puerto);
        }

        public Task<RespuestaSocket> IniciarSesionClienteAsync(string usuario, string contrasena) =>
            _socket.EnviarAsync("login_cliente", new { usuario, contrasena });

        public Task<RespuestaSocket> IniciarSesionEmpleadoAsync(string usuario, string contrasena) =>
            _socket.EnviarAsync("login_empleado", new { usuario, contrasena });

        public Task<RespuestaSocket> RegistrarClienteAsync(object datosCliente) =>
            _socket.EnviarAsync("registrar_paciente", datosCliente);

        public Task<RespuestaSocket> ListarEspecialidadesAsync() =>
            _socket.EnviarAsync("listar_especialidades");

        public Task<RespuestaSocket> ListarMedicosAsync() =>
            _socket.EnviarAsync("listar_medicos");

        public Task<RespuestaSocket> BuscarMedicosAsync(object filtros) =>
            _socket.EnviarAsync("buscar_medicos", filtros);

        public Task<RespuestaSocket> HorariosDisponiblesAsync(string codigoMedico, string? fecha) =>
            _socket.EnviarAsync("horarios_disponibles", new { codigo_medico = codigoMedico, fecha });

        public Task<RespuestaSocket> ListarCitasAsync(object filtros) =>
            _socket.EnviarAsync("listar_citas", filtros);

        public Task<RespuestaSocket> ReservarCitaAsync(object datosCita) =>
            _socket.EnviarAsync("reservar_cita", datosCita);

        public Task<RespuestaSocket> CancelarCitaAsync(int idCita) =>
            _socket.EnviarAsync("cancelar_cita", new { id_cita = idCita });

        public Task<RespuestaSocket> ReprogramarCitaAsync(int idCita, int idHorario) =>
            _socket.EnviarAsync("reprogramar_cita", new { id_cita = idCita, id_horario = idHorario });

        public Task<RespuestaSocket> ListarServiciosAsync() =>
            _socket.EnviarAsync("listar_servicios");

        public Task<RespuestaSocket> GenerarFacturaAsync(int idCita, object lineas) =>
            _socket.EnviarAsync("generar_factura", new { id_cita = idCita, lineas });

        public Task<RespuestaSocket> ObtenerFacturaAsync(int idCita) =>
            _socket.EnviarAsync("obtener_factura", new { id_cita = idCita });

        public Task<RespuestaSocket> RegistrarPagoAsync(int idCita, string metodoPago) =>
            _socket.EnviarAsync("registrar_pago", new { id_cita = idCita, metodo_pago = metodoPago });
    }
}
