using Microsoft.AspNetCore.Mvc;
using ProyectoClinicaWeb.Models;
using ProyectoClinicaWeb.Servicios;

namespace ProyectoClinicaWeb.Controllers
{
    public class MedicoController : Controller
    {
        private readonly IServicioClinica _servicioClinica;

        public MedicoController(IServicioClinica servicioClinica)
        {
            _servicioClinica = servicioClinica;
        }

        // /Medico   lista de especialidades, para elegir una
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var respuesta = await _servicioClinica.ListarEspecialidadesAsync();
            var especialidades = respuesta.Leer<List<Especialidad>>() ?? new();
            return View(especialidades);
        }

        // Medico/PorEspecialidad/3   médicos de esa especialidad
        [HttpGet]
        public async Task<IActionResult> PorEspecialidad(int id)
        {
            var filtros = new { ids_especialidad = new[] { id } };
            var respuesta = await _servicioClinica.BuscarMedicosAsync(filtros);

            if (!respuesta.FueExitoso)
            {
                TempData["MensajeError"] = respuesta.Mensaje;
                return RedirectToAction("Index");
            }

            var medicos = respuesta.Leer<List<Medico>>() ?? new();
            ViewBag.IdEspecialidad = id;
            return View(medicos);
        }

        // disponibilidad de citas de ese médico
        [HttpGet]
        public async Task<IActionResult> Horarios(string codigo, string? fecha)
        {
            var respuesta = await _servicioClinica.HorariosDisponiblesAsync(codigo, fecha);

            if (!respuesta.FueExitoso)
            {
                TempData["MensajeError"] = respuesta.Mensaje;
                return RedirectToAction("Index");
            }

            var horarios = respuesta.Leer<List<Horario>>() ?? new();
            ViewBag.CodigoMedico = codigo;
            ViewBag.Fecha = fecha;
            return View(horarios);
        }
    }
}