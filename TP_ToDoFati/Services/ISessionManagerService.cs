using Microsoft.AspNetCore.Http;

namespace TP_ToDoFati.Services
{
    public interface ISessionManagerService
    {
        void Add<T>(string key, T value, HttpContext context);
        T Get<T>(string key, HttpContext context);
        bool Exists(string key, HttpContext context);
        void SaveLastDisconnection(DateTime date);
        string? GetCurrentUsername(HttpContext context);
    }
}