using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace TP_ToDoFati.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionManagerService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void Add<T>(string key, T value, HttpContext context)
        {
            string json = JsonSerializer.Serialize(value);
            context.Session.SetString(key, json);
        }

        public T Get<T>(string key, HttpContext context)
        {
            string? json = context.Session.GetString(key);
            if (json == null)
            {
                return default(T)!;
            }
            return JsonSerializer.Deserialize<T>(json)!;
        }

        public bool Exists(string key, HttpContext context)
        {
            return !string.IsNullOrEmpty(context.Session.GetString(key));
        }

        public void SaveLastDisconnection(DateTime date)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context != null)
            {
                context.Session.SetString("LastDisconnection", date.ToString("yyyy-MM-dd HH:mm:ss"));
            }
        }


        public string? GetCurrentUsername(HttpContext context)
        {
            return context.Session.GetString("Username");
        }
    }
}