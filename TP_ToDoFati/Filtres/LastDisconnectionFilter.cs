using Microsoft.AspNetCore.Mvc.Filters;
using TP_ToDoFati.Services;

namespace TP_ToDoFati.Filtres
{
    public class LastDisconnectionFilter : IActionFilter
    {
        private readonly ISessionManagerService _sessionManager;

        public LastDisconnectionFilter(ISessionManagerService sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _sessionManager.SaveLastDisconnection(DateTime.Now);
        }
    }
}
