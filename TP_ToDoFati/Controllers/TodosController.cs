using Microsoft.AspNetCore.Mvc;
using TP_ToDoFati.Filtres;
using TP_ToDoFati.Mappers;
using TP_ToDoFati.Models;
using TP_ToDoFati.Services;
using TP_ToDoFati.ViewModels;

namespace TP_ToDoFati.Controllers
{
    [ServiceFilter(typeof(AuthenticationFilter))]
    public class TodosController : Controller
    {
        private readonly ISessionManagerService _session;
        private readonly ITodoStorageService _todoStorage;

        public TodosController(ISessionManagerService session, ITodoStorageService todoStorage)
        {
            _session = session;
            _todoStorage = todoStorage;
        }

        private List<Todo> GetUserTodos()
        {
            string? username = _session.GetCurrentUsername(HttpContext);
            if (string.IsNullOrEmpty(username))
            {
                return new List<Todo>();
            }

            // Charger depuis le fichier
            return _todoStorage.LoadTodos(username);
        }

        private void SaveUserTodos(List<Todo> todos)
        {
            string? username = _session.GetCurrentUsername(HttpContext);
            if (!string.IsNullOrEmpty(username))
            {
                _todoStorage.SaveTodos(username, todos);
            }
        }

        public IActionResult Index()
        {
            List<Todo> list = GetUserTodos();
            ViewBag.count = list.Count;
            ViewBag.Username = _session.GetCurrentUsername(HttpContext);
            return View(list);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(TodoAddVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            List<Todo> list = GetUserTodos();
            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            list.Add(todo);
            SaveUserTodos(list);

            TempData["SuccessMessage"] = "Tâche ajoutée avec succès !";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            List<Todo> list = GetUserTodos();

            if (id >= 0 && id < list.Count)
            {
                list.RemoveAt(id);
                SaveUserTodos(list);
                TempData["SuccessMessage"] = "Tâche supprimée avec succès !";
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            List<Todo> list = GetUserTodos();

            if (id >= 0 && id < list.Count)
            {
                Todo todo = list[id];
                TodoAddVm vm = TodoMapper.GetTodoAddVMFromTodo(todo);
                ViewBag.TodoId = id;
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Edit(int id, TodoAddVm vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TodoId = id;
                return View(vm);
            }

            List<Todo> list = GetUserTodos();

            if (id >= 0 && id < list.Count)
            {
                Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
                list[id] = todo;
                SaveUserTodos(list);
                TempData["SuccessMessage"] = "Tâche modifiée avec succès !";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}