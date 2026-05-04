using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class TokenModel : IAuditableModel, IAuthorizableModel
    {
        public int Id { get; set; }

        [DisplayName("Contrat")]
        [Required(ErrorMessage = "Le champ « Contrat » est obligatoire.")]
        public int IdSmartContract { get; set; }

        [DisplayName("% de propriété de l’actif")]
        [Required(ErrorMessage = "Le champ « % de propriété de l’actif » est obligatoire.")]
        public decimal ValPourctActif { get; set; }

        [DisplayName("Valeur")]
        [Required(ErrorMessage = "Le champ « Valeur » est obligatoire.")]
        public decimal ValToken { get; set; }

        [DisplayName("URI")]
        [Required(ErrorMessage = "Le champ « URI » est obligatoire.")]
        public required string UriToken { get; set; }

        [DisplayName("Adresse")]
        [Required(ErrorMessage = "Le champ « Adresse » est obligatoire.")]
        public required string AdresseBlockchain { get; set; }

        [DisplayName("Statut")]
        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public bool PeutEtreVisualise { get; set; }
        public bool PeutEtreModifie { get; set; }
        public bool PeutEtreSupprime { get; set; }
        public string LibelleStatut => StatutNavigation.Libelle;

        public virtual required SmartContractModel SmartContractNavigation { get; set; }
        public virtual required StatutModel StatutNavigation { get; set; }
        public ICollection<FractionTokenModel>? Fractions { get; set; } = new List<FractionTokenModel>();
    }
}