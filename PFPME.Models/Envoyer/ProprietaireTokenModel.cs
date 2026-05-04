using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class ProprietaireTokenModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Propriétaire » est obligatoire.")]
        public int IdProprietaire { get; set; }

        public int? IdToken { get; set; }
        public int? IdFractionToken { get; set; }

        [Required(ErrorMessage = "Le champ « % de possession » est obligatoire.")]
        public decimal PourcentageDetenu { get; set; }

        public DateTime DahAttribution { get; set; }
        public decimal Montant { get; set; }

        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}