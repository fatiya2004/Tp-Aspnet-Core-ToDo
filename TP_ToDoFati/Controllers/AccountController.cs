using Microsoft.AspNetCore.Mvc;

namespace TP_ToDoFati.Controllers
{
    public class AccountController : Controller
    {
        private const string LAST_DISCONNECTION_COOKIE = "LastDisconnection";
        private const int COOKIE_EXPIRATION_DAYS = 365;

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username))
            {
                ViewBag.Error = "Nom d'utilisateur invalide";
                return View();
            }

            HttpContext.Session.SetString("Username", username);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            SaveDisconnectionTime();
            ClearSession();
            return RedirectToAction("Login");
        }

        private void SaveDisconnectionTime()
        {
            var options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(COOKIE_EXPIRATION_DAYS),
                HttpOnly = true,
                IsEssential = true
            };
            string disconnectionTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Response.Cookies.Append(LAST_DISCONNECTION_COOKIE, disconnectionTime, options);
        }

        private void ClearSession()
        {
            HttpContext.Session.Clear();
        }
    }
}