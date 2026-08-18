using Microsoft.AspNetCore.Mvc;
using ProyectoClinicaWeb.Models;
using ProyectoClinicaWeb.Servicios;

namespace ProyectoClinicaWeb.Controllers
{
    public class FacturacionController : Controller
    {
        private readonly IServicioClinica _servicioClinica;

        public FacturacionController(IServicioClinica servicioClinica)
        {
            _servicioClinica = servicioClinica;
        }

        private bool EsEmpleado() => HttpContext.Session.GetString("TipoUsuario") == "Empleado";

        // 
        // Sin restricción de rol: tanto el cliente como
        // el empleado  necesitan poder ver esta pantalla
        [HttpGet]
        public async Task<IActionResult> VerFactura(int idCita)
        {
            var respuesta = await _servicioClinica.ObtenerFacturaAsync(idCita);

            if (!respuesta.FueExitoso)
            {
                TempData["MensajeError"] = respuesta.Mensaje;
                return RedirectToAction("Index", "Cita");
            }

            var datos = respuesta.Leer<FacturaConDetalle>();
            return View(datos);
        }

        // catálogo de servicios para armar la factura
        [HttpGet]
        public async Task<IActionResult> Cobrar(int idCita)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.ListarServiciosAsync();
            var servicios = respuesta.Leer<List<Servicio>>() ?? new();

            ViewBag.IdCita = idCita;
            return View(servicios);
        }

        // Facturacion/GenerarFactura
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarFactura(int idCita, List<LineaServicio> lineas)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var lineasSocket = lineas
                .Where(l => l.Cantidad > 0)
                .Select(l => new { id_servicio = l.IdServicio, cantidad = l.Cantidad });

            var respuesta = await _servicioClinica.GenerarFacturaAsync(idCita, lineasSocket);

            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("VerFactura", new { idCita });
        }

        //Facturacion/Pagar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pagar(int idCita, string metodoPago)
        {
            if (!EsEmpleado()) return RedirectToAction("Login", "Account");

            var respuesta = await _servicioClinica.RegistrarPagoAsync(idCita, metodoPago);
            TempData[respuesta.FueExitoso ? "MensajeExito" : "MensajeError"] = respuesta.Mensaje;
            return RedirectToAction("VerFactura", new { idCita });
        }
    }

    // Forma exacta en la que responde: { "factura": {...}, "detalles": [...] }
    public class FacturaConDetalle
    {
        public Factura Factura { get; set; } = new();
        public List<DetalleFactura> Detalles { get; set; } = new();
    }
}