using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class TokenModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Contrat » est obligatoire.")]
        public int IdSmartContract { get; set; }

        [Required(ErrorMessage = "Le champ « % de propriété de l’actif » est obligatoire.")]
        public decimal ValPourctActif { get; set; }

        [Required(ErrorMessage = "Le champ « Valeur » est obligatoire.")]
        public decimal ValToken { get; set; }

        [Required(ErrorMessage = "Le champ « URI » est obligatoire.")]
        public required string UriToken { get; set; }

        [Required(ErrorMessage = "Le champ « Adresse » est obligatoire.")]
        public required string AdresseBlockchain { get; set; }

        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}