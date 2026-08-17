using Microsoft.AspNetCore.Mvc;
using ProyectoClinicaWeb.Models;
using ProyectoClinicaWeb.Servicios;

namespace ProyectoClinicaWeb.Controllers
{
    public class CitaController : Controller
    {
        private readonly IServicioClinica _servicioClinica;

        public CitaController(IServicioClinica servicioClinica)
        {
            _servicioClinica = servicioClinica;
        }

        // Identificación real del paciente (guardada en la sesión al hacer login)
        private string? ReferenciaCliente => HttpContext.Session.GetString("Referencia");

        // Cita -> historial de citas del cliente logueado
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(ReferenciaCliente))
            {
                return RedirectToAction("Login", "Account");
            }

            var filtros = new { identificacion_paciente = ReferenciaCliente };
            var respuesta = await _servicioClinica.ListarCitasAsync(filtros);

            var citas = respuesta.Leer<List<Cita>>() ?? new();
            return View(citas);
        }

        // POST: /Cita/Agendar (viene desde Views/Medico/Horarios.cshtml)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agendar(ReservarCitaView modelo)
        {
            if (string.IsNullOrEmpty(ReferenciaCliente))
            {
                return RedirectToAction("Login", "Account");
            }

            var datosCita = new
            {
                identificacion_paciente = ReferenciaCliente,
                codigo_medico = modelo.CodigoMedico,
                id_horario = modelo.IdHorario
            };

            var respuesta = await _servicioClinica.ReservarCitaAsync(datosCita);

            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Index");
        }

        // POST: /Cita/Cancelar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int idCita)
        {
            var respuesta = await _servicioClinica.CancelarCitaAsync(idCita);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Index");
        }

        // GET: /Cita/Reprogramar/5 -> elegir un horario nuevo del mismo médico
        [HttpGet]
        public async Task<IActionResult> Reprogramar(int id)
        {
            var respuestaCitas = await _servicioClinica.ListarCitasAsync(
                new { identificacion_paciente = ReferenciaCliente });
            var cita = (respuestaCitas.Leer<List<Cita>>() ?? new())
                .FirstOrDefault(c => c.IdCita == id);

            if (cita is null)
            {
                TempData["MensajeError"] = "No se encontró la cita indicada.";
                return RedirectToAction("Index");
            }

            var respuestaHorarios = await _servicioClinica.HorariosDisponiblesAsync(cita.CodigoMedico, null);
            var horarios = respuestaHorarios.Leer<List<Horario>>() ?? new();

            ViewBag.IdCita = id;
            return View(horarios);
        }

        // POST: /Cita/Reprogramar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reprogramar(ReprogramarCitaView modelo)
        {
            var respuesta = await _servicioClinica.ReprogramarCitaAsync(modelo.IdCita, modelo.IdHorario);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Index");
        }
    }
}