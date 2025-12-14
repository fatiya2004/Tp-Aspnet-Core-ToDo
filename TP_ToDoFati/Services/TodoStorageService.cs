using System.Text.Json;
using TP_ToDoFati.Models;

namespace TP_ToDoFati.Services
{
    public interface ITodoStorageService
    {
        List<Todo> LoadTodos(string username);
        void SaveTodos(string username, List<Todo> todos);
        void DeleteUserTodos(string username);
    }

    public class TodoStorageService : ITodoStorageService
    {
        private readonly string _dataDirectory;

        public TodoStorageService()
        {
            _dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Todos");
            EnsureDataDirectoryExists();
        }

        private void EnsureDataDirectoryExists()
        {
            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }
        }

        private string GetUserFilePath(string username)
        {
            // Nettoyer le username pour éviter les problèmes de fichiers
            string safeUsername = string.Join("_", username.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(_dataDirectory, $"{safeUsername}.json");
        }

        public List<Todo> LoadTodos(string username)
        {
            try
            {
                string filePath = GetUserFilePath(username);

                if (!File.Exists(filePath))
                {
                    return new List<Todo>();
                }

                string json = File.ReadAllText(filePath);
                var todos = JsonSerializer.Deserialize<List<Todo>>(json);
                return todos ?? new List<Todo>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement des todos : {ex.Message}");
                return new List<Todo>();
            }
        }

        public void SaveTodos(string username, List<Todo> todos)
        {
            try
            {
                string filePath = GetUserFilePath(username);
                string json = JsonSerializer.Serialize(todos, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la sauvegarde des todos : {ex.Message}");
            }
        }

        public void DeleteUserTodos(string username)
        {
            try
            {
                string filePath = GetUserFilePath(username);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression des todos : {ex.Message}");
            }
        }
    }
}