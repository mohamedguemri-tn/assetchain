using PFPME.Helpers;
using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class ProprietaireModel : IAuditableModel, IAuthorizableModel
    {


        public int Id { get; set; }

        [DisplayName("Nom abréger")]
        [Required(ErrorMessage = "Le champ « Nom abréger » est obligatoire.")]
        public required string NomAbreger { get; set; }

        [DisplayName("Nom complet")]
        [Required(ErrorMessage = "Le champ « Nom complet » est obligatoire.")]
        public required string NomComplet { get; set; }

        [DisplayName("Numéro Fiscal")]
        [Required(ErrorMessage = "Le champ « Numéro Fiscal » est obligatoire.")]
        public required string NumFiscal { get; set; }

        [DisplayName("Peut gérer les Tokens (PME)")]
        public bool? PeutGererToken { get; set; }

        [DisplayName("Type propriétaire")]
        [Required(ErrorMessage = "Le champ « Type propriétaire » est obligatoire.")]
        public int IdTypeProprietaire { get; set; }

        [DisplayName("Secteur d’activité")]
        [Required(ErrorMessage = "Le champ « Secteur d’activité » est obligatoire.")]
        public int IdSecteurActivite { get; set; }

        [DisplayName("Adresse")]
        public string? Adresse { get; set; }

        [DisplayName("Ville")]
        public string? Ville { get; set; }

        [DisplayName("Pays")]
        public string? Pays { get; set; }

        [DisplayName("Nom contact")]
        public string? NomContact { get; set; }

        [DisplayName("Courriel")]
        [RegularExpression(@"^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,5})$", ErrorMessage = "Le champ « Courriel » doit respecter un format valide")]
        public string? Courriel { get; set; }

        [DisplayName("Site web")]
        public string? Site { get; set; }

        [DisplayName("Téléphone")]
        public string? Telephone { get; set; }

        [DisplayName("Date fondation")]
        public DateTime? DatFondation { get; set; }

        [DisplayName("Statut")]
        [Required(ErrorMessage = "Le champ « Statut » est obligatoire.")]
        public required string Statut { get; set; }

        public bool isApproved { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public bool PeutEtreVisualise { get; set; }
        public bool PeutEtreModifie { get; set; }
        public bool PeutEtreSupprime { get; set; }
        public virtual required TypeProprietaireModel TypeProprietaireNavigation { get; set; }
        public virtual required SecteurActiviteModel SecteurActiviteNavigation { get; set; }
        public virtual required StatutModel StatutNavigation { get; set; }

        //public string? LibelleStatut => StatutNavigation.Libelle;
        //public bool EstPme => TypeProprietaireNavigation.Code == Constante.COD_PME;
        //public bool EstGarant => TypeProprietaireNavigation.Code == Constante.COD_GARNT;
        //public bool EstInvestisseur => Constante.COD_INVS.Contains(TypeProprietaireNavigation.Code);

    }
}