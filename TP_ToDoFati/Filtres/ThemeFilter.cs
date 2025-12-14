using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TP_ToDoFati.Services;

namespace TP_ToDoFati.Filtres
{
    public class ThemeFilter : IActionFilter
    {
        private readonly IThemeService _themeService;

        public ThemeFilter(IThemeService themeService)
        {
            _themeService = themeService;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var controller = context.Controller as Controller;
            if (controller != null)
            {
                string theme = _themeService.GetCurrentTheme(context.HttpContext);
                controller.ViewBag.Theme = theme;
                controller.ViewBag.ThemeClass = _themeService.GetThemeClass(theme);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}