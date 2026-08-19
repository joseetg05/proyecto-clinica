using Microsoft.AspNetCore.Mvc;
using ProyectoClinicaWeb.Models;
using ProyectoClinicaWeb.Servicios;

namespace ProyectoClinicaWeb.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly IServicioClinica _servicioClinica;

        public EmpleadoController(IServicioClinica servicioClinica)
        {
            _servicioClinica = servicioClinica;
        }

        private bool EsEmpleado() => HttpContext.Session.GetString("TipoUsuario") == "Empleado";

        [HttpGet]
        public IActionResult Index()
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            ViewBag.Identificacion = HttpContext.Session.GetString("Identificacion");
            return View();
        }

        //mantenimiento de clientes y empleados
        [HttpGet]
        public async Task<IActionResult> Usuarios(bool incluirInactivos = false)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.ListarUsuariosAsync(incluirInactivos);
            var usuarios = respuesta.Leer<List<Usuario>>() ?? new();

            ViewBag.IncluirInactivos = incluirInactivos;
            return View(usuarios);
        }

        // RegistrarEmpleado
        [HttpGet]
        public IActionResult RegistrarEmpleado()
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            return View(new RegistrarEmpleadoViewModel());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarEmpleado(RegistrarEmpleadoViewModel modelo)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(modelo);

            var datosUsuario = new
            {
                usuario = modelo.Usuario,
                contrasena = modelo.Contrasena,
                rol = modelo.Rol,
                referencia = modelo.Referencia,
                activo = true
            };

            var respuesta = await _servicioClinica.RegistrarUsuarioAsync(datosUsuario);

            if (!respuesta.FueExitoso)
            {
                ModelState.AddModelError(string.Empty, respuesta.Mensaje);
                return View(modelo);
            }

            TempData["MensajeExito"] = "Empleado registrado correctamente.";
            return RedirectToAction("Usuarios");
        }

        // Empleado/Desactivar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(string usuario)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.EliminarUsuarioAsync(usuario);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Usuarios");
        }

        // Empleado/Reactivar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reactivar(string usuario)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.ReactivarUsuarioAsync(usuario);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Usuarios");
        }

        //Empleado/Medicos
        [HttpGet]
        public async Task<IActionResult> Medicos()
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.ListarMedicosAsync();
            var medicos = respuesta.Leer<List<Medico>>() ?? new();
            return View(medicos);
        }

        // GET: /Empleado/RegistrarMedico
        [HttpGet]
        public async Task<IActionResult> RegistrarMedico()
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.ListarEspecialidadesAsync();
            ViewBag.Especialidades = respuesta.Leer<List<Especialidad>>() ?? new();
            return View(new RegistrarMedicoViewModel());
        }

        // Empleado/RegistrarMedico
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarMedico(RegistrarMedicoViewModel modelo)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid)
            {
                var respEsp = await _servicioClinica.ListarEspecialidadesAsync();
                ViewBag.Especialidades = respEsp.Leer<List<Especialidad>>() ?? new();
                return View(modelo);
            }

            var datosMedico = new
            {
                codigo = modelo.Codigo,
                identificacion = modelo.Identificacion,
                nombre = modelo.Nombre,
                apellido1 = modelo.Apellido1,
                apellido2 = modelo.Apellido2,
                telefono_personal = modelo.TelefonoPersonal,
                correo_personal = modelo.CorreoPersonal,
                telefono_clinica = modelo.TelefonoClinica,
                correo_clinica = modelo.CorreoClinica,
                especialidades = modelo.Especialidades
            };

            var respuesta = await _servicioClinica.RegistrarMedicoAsync(datosMedico);

            if (!respuesta.FueExitoso)
            {
                ModelState.AddModelError(string.Empty, respuesta.Mensaje);
                var respEsp = await _servicioClinica.ListarEspecialidadesAsync();
                ViewBag.Especialidades = respEsp.Leer<List<Especialidad>>() ?? new();
                return View(modelo);
            }

            TempData["MensajeExito"] = "Médico registrado correctamente.";
            return RedirectToAction("Medicos");
        }

        // Empleado/DesactivarMedico
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DesactivarMedico(string codigo)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            var respuesta = await _servicioClinica.EliminarMedicoAsync(codigo);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Medicos");
        }

        // Empleado/ReactivarMedico
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReactivarMedico(string codigo)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            var respuesta = await _servicioClinica.ReactivarMedicoAsync(codigo);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Medicos");
        }

        // Empleado/Especialidades
        [HttpGet]
        public async Task<IActionResult> Especialidades()
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            var respuesta = await _servicioClinica.ListarEspecialidadesAsync();
            var especialidades = respuesta.Leer<List<Especialidad>>() ?? new();
            return View(especialidades);
        }

        // Empleado/RegistrarEspecialidad
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistrarEspecialidad(RegistrarEspecialidadViewModel modelo)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.RegistrarEspecialidadAsync(modelo.Nombre);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Especialidades");
        }

        // Empleado/EliminarEspecialidad
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarEspecialidad(int idEspecialidad)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            var respuesta = await _servicioClinica.EliminarEspecialidadAsync(idEspecialidad);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("Especialidades");
        }

        // GenerarHorarios
        [HttpGet]
        public async Task<IActionResult> GenerarHorarios()
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");
            var respuesta = await _servicioClinica.ListarMedicosAsync();
            ViewBag.Medicos = respuesta.Leer<List<Medico>>() ?? new();
            return View(new GenerarHorariosViewModel());
        }

        // Empleado/GenerarHorarios
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarHorarios(GenerarHorariosViewModel modelo)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.GenerarHorariosAsync(
                modelo.CodigoMedico, modelo.Fecha, modelo.HoraInicio, modelo.HoraFin);

            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("GenerarHorarios");
        }

        // GET: /Empleado/HorarioSemanal -> se elige el médico de la lista
        [HttpGet]
        public async Task<IActionResult> HorarioSemanal()
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.ListarMedicosAsync();
            ViewBag.Medicos = respuesta.Leer<List<Medico>>() ?? new();
            return View(new BuscarMedicoViewModel());
        }

        // POST: /Empleado/HorarioSemanal -> resultados de la búsqueda
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HorarioSemanal(BuscarMedicoViewModel modelo)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var filtros = new
            {
                nombre = modelo.Nombre,
                identificacion = modelo.Identificacion,
                ids_especialidad = modelo.IdEspecialidad.HasValue ? new[] { modelo.IdEspecialidad.Value } : null
            };

            var respuesta = await _servicioClinica.BuscarMedicosAsync(filtros);
            var medicos = respuesta.Leer<List<Medico>>() ?? new();

            // Si hay un solo resultado, saltamos directo a su horario
            if (medicos.Count == 1)
            {
                return RedirectToAction("HorarioSemanalDetalle", new { codigo = medicos[0].Codigo });
            }

            return View("ResultadosBusquedaMedico", medicos);
        }

        // GET: /Empleado/HorarioSemanalDetalle
        [HttpGet]
        public async Task<IActionResult> HorarioSemanalDetalle(string codigo, string? fecha)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var fechaReferencia = string.IsNullOrEmpty(fecha) ? DateTime.Today : DateTime.Parse(fecha);

            // Permite ver hasta un mes atrás y un mes adelante
            if (fechaReferencia < DateTime.Today.AddMonths(-1) || fechaReferencia > DateTime.Today.AddMonths(1))
            {
                TempData["MensajeError"] = "Solo se puede consultar hasta un mes atrás o adelante de hoy.";
                return RedirectToAction("HorarioSemanal");
            }

            // Se calcula el lunes de la semana que contiene esa fecha
            int diasDesdeLunes = ((int)fechaReferencia.DayOfWeek + 6) % 7;
            var lunes = fechaReferencia.AddDays(-diasDesdeLunes);

            var respHorarios = await _servicioClinica.ListarHorariosAsync(codigo, null);
            var horariosSemana = (respHorarios.Leer<List<Horario>>() ?? new())
                .Where(h => DateTime.TryParse(h.Fecha, out var f) && f >= lunes && f <= lunes.AddDays(6))
                .OrderBy(h => h.Fecha).ThenBy(h => h.HoraInicio)
                .ToList();

            var respCitas = await _servicioClinica.ListarCitasAsync(new { codigo_medico = codigo });
            var citas = respCitas.Leer<List<Cita>>() ?? new();

            // el campo, la cita que lo ocupa (si la tiene) y los
            // datos básicos del paciente
            var filas = new List<FilaHorarioSemanal>();
            foreach (var slot in horariosSemana)
            {
                var citaSlot = citas.FirstOrDefault(c => c.IdHorario == slot.IdHorario && c.Estado != "Cancelada");
                var fila = new FilaHorarioSemanal { Horario = slot, Cita = citaSlot };

                if (citaSlot != null)
                {
                    var respPaciente = await _servicioClinica.ObtenerPacienteAsync(citaSlot.IdentificacionPaciente);
                    var paciente = respPaciente.Leer<Paciente>();
                    fila.NombrePaciente = paciente?.NombreCompleto;
                    fila.TelefonoPaciente = paciente?.Telefono;
                    fila.CorreoPaciente = paciente?.Correo;
                }

                filas.Add(fila);
            }

            ViewBag.CodigoMedico = codigo;
            ViewBag.Lunes = lunes;
            return View(filas);
        }
    }
}