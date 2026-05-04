using PFPME.Helpers.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;


namespace PFPME.Models.Envoyer
{
    public class ProprietaireModel : IAuditableModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le champ « Nom abréger » est obligatoire.")]
        public required string NomAbreger { get; set; }

        [Required(ErrorMessage = "Le champ « Nom complet » est obligatoire.")]
        public required string NomComplet { get; set; }

        [Required(ErrorMessage = "Le champ « Numéro Fiscal » est obligatoire.")]
        public required string NumFiscal { get; set; }

        public bool? PeutGererToken { get; set; }

        [Required(ErrorMessage = "Le champ « Type propriétaire » est obligatoire.")]
        public int IdTypeProprietaire { get; set; }

        [Required(ErrorMessage = "Le champ « Secteur d’activité » est obligatoire.")]
        public int IdSecteurActivite { get; set; }

        public string? Adresse { get; set; }

        public bool isApproved { get; set; } = false;

        public string? Ville { get; set; }
        public string? Pays { get; set; }
        public string? NomContact { get; set; }

        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Le champ « Courriel » doit respecter un format valide")]
        public string? Courriel { get; set; }

        public string? Site { get; set; }
        public string? Telephone { get; set; }
        public DateTime? DatFondation { get; set; }

        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}