using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class StandardTokenModel : IAuditableModel, IAuthorizableModel
    {
        public int Id { get; set; }

        [DisplayName("Contrat")]
        [Required(ErrorMessage = "Le champ « Contrat » est obligatoire.")]
        public int IdSmartContract { get; set; }

        [DisplayName("Standard")]
        [Required(ErrorMessage = "Le champ « Standard » est obligatoire.")]
        public required string Standard { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public bool PeutEtreVisualise { get; set; }
        public bool PeutEtreModifie { get; set; }
        public bool PeutEtreSupprime { get; set; }

        public virtual required SmartContractModel SmartContractNavigation { get; set; }
    }
}