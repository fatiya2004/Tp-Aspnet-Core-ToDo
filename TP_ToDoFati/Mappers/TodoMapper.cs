using TP_ToDoFati.Models;
using TP_ToDoFati.ViewModels;

namespace TP_ToDoFati.Mappers
{
    public static class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVm vm)
        {
            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut
            };
        }

        public static TodoAddVm GetTodoAddVMFromTodo(Todo todo)
        {
            return new TodoAddVm
            {
                Libelle = todo.Libelle,
                Description = todo.Description,
                DateLimite = todo.DateLimite,
                Statut = todo.Statut
            };
        }
    }
}