using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class SmartContractTousModel : IAuditableModel
    {
        public int Id { get; set; }
        public int? IdContractOrigin { get; set; }

        [Required(ErrorMessage = "Le champ « Adresse du contrat » est obligatoire.")]
        public required string AdresseContrat { get; set; }

        [Required(ErrorMessage = "Le champ « Nom abréger » est obligatoire.")]
        public required string BlockchainNetwork { get; set; }

        [Required(ErrorMessage = "Le champ « Endpoint » est obligatoire.")]
        public required string Endpoint { get; set; }

        public string? Description { get; set; }
        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public ICollection<StandardTokenModel> Standards { get; set; } = new List<StandardTokenModel>();
        public ICollection<ActifModel> Actifs { get; set; } = new List<ActifModel>();
    }
}