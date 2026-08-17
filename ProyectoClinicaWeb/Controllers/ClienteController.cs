using Microsoft.AspNetCore.Mvc;

namespace ProyectoClinicaWeb.Controllers
{
    public class ClienteController : Controller
    {
        // GET: /Cliente
        [HttpGet]
        public IActionResult Index()
        {
            // si no hay sesión activa o el usuario
            // no es de tipo "Cliente", se manda de vuelta al login
            var tipoUsuario = HttpContext.Session.GetString("TipoUsuario");
            if (string.IsNullOrEmpty(tipoUsuario) || tipoUsuario != "Cliente")
            {
                return RedirectToAction("Login", "Account");
            }

            // Se le pasa la identificación a la vista para el saludo
            ViewBag.Identificacion = HttpContext.Session.GetString("Identificacion");

            return View();
        }
    }
}
