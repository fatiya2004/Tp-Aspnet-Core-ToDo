namespace TP_ToDoFati.Services
{
    public class ThemeService : IThemeService
    {
        private const string THEME_COOKIE_NAME = "Theme";
        private const string DEFAULT_THEME = "light";
        private const int COOKIE_EXPIRATION_DAYS = 30;

        public string GetCurrentTheme(HttpContext context)
        {
            return context.Request.Cookies[THEME_COOKIE_NAME] ?? DEFAULT_THEME;
        }

        public void SetTheme(HttpContext context, string theme)
        {
            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(COOKIE_EXPIRATION_DAYS),
                HttpOnly = true,
                IsEssential = true
            };
            context.Response.Cookies.Append(THEME_COOKIE_NAME, theme, options);
        }

        public string GetThemeClass(string theme)
        {
            return theme == "dark" ? "theme-dark" : "theme-light";
        }

        public string ToggleTheme(HttpContext context)
        {
            string currentTheme = GetCurrentTheme(context);
            string newTheme = currentTheme == "light" ? "dark" : "light";
            SetTheme(context, newTheme);
            return newTheme;
        }
    }
}