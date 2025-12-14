using System.ComponentModel.DataAnnotations;

namespace todos1tp.ViewModels
{
    public class TodoEditVm
    {

        public string Libelle { get; set; }

        public string Description { get; set; }

        public DateTime DateLimite { get; set; }

        public string Statut { get; set; }
    }
}
