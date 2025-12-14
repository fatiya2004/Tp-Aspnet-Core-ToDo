namespace TP_ToDoFati.Services
{

    public class LoggingService : ILoggingService
    {
        private readonly string _logFilePath;
        private readonly object _lockObject = new object();

        public LoggingService()
        {
            _logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "actions.log");
            EnsureLogDirectoryExists();
        }

        private void EnsureLogDirectoryExists()
        {
            string? directory = Path.GetDirectoryName(_logFilePath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public void LogAction(string username, string controllerName, string actionName)
        {
            string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logEntry = $"{dateTime} – {username} – {controllerName} – {actionName}";


            lock (_lockObject)
            {
                try
                {
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur lors de l'écriture du log : {ex.Message}");
                }
            }
        }
    }
}