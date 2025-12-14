using Microsoft.AspNetCore.Mvc;
using TP_ToDoFati.Services;

namespace TP_ToDoFati.Controllers
{
    public class ThemeController : Controller
    {
        private readonly IThemeService _themeService;

        public ThemeController(IThemeService themeService)
        {
            _themeService = themeService;
        }

        public IActionResult Switch()
        {
            _themeService.ToggleTheme(HttpContext);

            // Rediriger vers la page précédente
            string referer = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            // Fallback : rediriger vers Todos si pas de referer
            return RedirectToAction("Index", "Todos");
        }
    }
}