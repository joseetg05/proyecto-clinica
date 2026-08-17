using Microsoft.AspNetCore.Mvc;

namespace ProyectoClinicaWeb.Controllers
{
    public class EmpleadoController : Controller
    {
        // GET: /Empleado
        [HttpGet]
        public IActionResult Index()
        {
            // Protección: si no hay sesión activa, o el "usuario" logueado
            // es en realidad un Cliente, se manda de vuelta al login.
            // En Login de AccountController, TipoUsuario guarda "Cliente" o "Empleado",
            // tal como lo eligió la persona
            var tipoUsuario = HttpContext.Session.GetString("TipoUsuario");
            if (string.IsNullOrEmpty(tipoUsuario) || tipoUsuario != "Empleado")
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Identificacion = HttpContext.Session.GetString("Identificacion");

            return View();
        }
    }
}
