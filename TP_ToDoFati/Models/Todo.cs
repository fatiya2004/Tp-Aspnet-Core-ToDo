using System.ComponentModel.DataAnnotations;
using TP_ToDoFati.Enums;

namespace TP_ToDoFati.Models
{
    public class Todo
    {

        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }

        public DateTime DateLimite { get; set; }

        public State Statut { get; set; }
    }
}
