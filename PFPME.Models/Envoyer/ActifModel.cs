using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class ActifModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « PME » est obligatoire.")]
        public int IdPme { get; set; }

        [Required(ErrorMessage = "Le champ « Garant » est obligatoire.")]
        public int IdGarant { get; set; }

        [Required(ErrorMessage = "Le champ « Type » est obligatoire.")]
        public int IdType { get; set; }

        public int? IdSmartContract { get; set; }

        [Required(ErrorMessage = "Le champ « Nom » est obligatoire.")]
        public required string Nom { get; set; }

        public string? Description { get; set; }

        public DateTime? DatAcquisition { get; set; }

        [Required(ErrorMessage = "Le champ « Nombre d'unités » est obligatoire.")]
        public int NbrUnite { get; set; }

        [Required(ErrorMessage = "Le champ « Valeur unitaire » est obligatoire.")]
        public decimal ValUnitaire { get; set; }

        public string? Localisation { get; set; }

        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

    }
}