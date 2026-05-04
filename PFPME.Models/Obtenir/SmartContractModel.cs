using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class SmartContractModel : IAuditableModel, IAuthorizableModel
    {
        public int Id { get; set; }

        [DisplayName("Contrat d’origine")]
        public int? IdContractOrigin { get; set; }

        [DisplayName("Adresse du contrat")]
        [Required(ErrorMessage = "Le champ « Adresse du contrat » est obligatoire.")]
        public required string AdresseContrat { get; set; }

        [DisplayName("Réseau blockchain")]
        [Required(ErrorMessage = "Le champ « Nom abréger » est obligatoire.")]
        public required string BlockchainNetwork { get; set; }

        [DisplayName("Endpoint")]
        [Required(ErrorMessage = "Le champ « Endpoint » est obligatoire.")]
        public required string Endpoint { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public bool PeutEtreVisualise { get; set; }
        public bool PeutEtreModifie { get; set; }
        public bool PeutEtreSupprime { get; set; }

        /// <summary>
        /// Navigation pour le contrat origin
        /// </summary>
        public SmartContractModel? ContractOrigin { get; set; }

        /// <summary>
        /// Navigation pour le contrat lié
        /// </summary>
        [DisplayName("Contrat lié")]
        public SmartContractModel? ContractLie { get; set; }

        public ICollection<StandardTokenModel> Standards { get; set; } = new List<StandardTokenModel>();
        public ICollection<ActifModel> Actifs { get; set; } = new List<ActifModel>();
    }
}