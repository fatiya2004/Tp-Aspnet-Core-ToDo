namespace TP_ToDoFati.Services
{
    public interface IThemeService
    {
        string GetCurrentTheme(HttpContext context);
        void SetTheme(HttpContext context, string theme);
        string GetThemeClass(string theme);
        string ToggleTheme(HttpContext context);
    }
}
