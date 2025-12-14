using System.ComponentModel.DataAnnotations;
using TP_ToDoFati.Enums;

namespace TP_ToDoFati.ViewModels
{
    public class TodoAddVm
    {
        [Required(ErrorMessage = "Le libelle est obligatoire")]
        public string Libelle { get; set; }
        [Required]
        public string Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        [Required]
        public State Statut { get; set; }
    }
}
