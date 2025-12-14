namespace TP_ToDoFati.Services
{
    public interface ILoggingService
    {
        void LogAction(string username, string controllerName, string actionName);
    }
}
