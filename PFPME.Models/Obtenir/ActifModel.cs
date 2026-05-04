using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class ActifModel : IAuditableModel, IAuthorizableModel
    {
        public int Id { get; set; }

        [DisplayName("PME")]
        [Required(ErrorMessage = "Le champ « PME » est obligatoire.")]
        public int IdPme { get; set; }

        [DisplayName("Garant")]
        [Required(ErrorMessage = "Le champ « Garant » est obligatoire.")]
        public int IdGarant { get; set; }

        [DisplayName("Type")]
        [Required(ErrorMessage = "Le champ « Type » est obligatoire.")]
        public int IdType { get; set; }

        [DisplayName("Contrat")]
        public int? IdSmartContract { get; set; }

        [DisplayName("Nom")]
        [Required(ErrorMessage = "Le champ « Nom » est obligatoire.")]
        public required string Nom { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }

        [DisplayName("Date acquisition")]
        public DateTime? DatAcquisition { get; set; }

        [DisplayName("Nombre d'unités")]
        [Required(ErrorMessage = "Le champ « Nombre d'unités » est obligatoire.")]
        public int NbrUnite { get; set; }

        [DisplayName("Valeur unitaire")]
        [Required(ErrorMessage = "Le champ « Valeur unitaire » est obligatoire.")]
        public decimal ValUnitaire { get; set; }

        [DisplayName("Localisation")]
        public string? Localisation { get; set; }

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
        //public string LibelleStatut => StatutNavigation.Libelle; c etait le probleme ici

        public virtual required ProprietaireModel PmeNavigation { get; set; }
        public virtual required ProprietaireModel GarantNavigation { get; set; }
        public virtual required TypeActifModel TypeNavigation { get; set; }
        public virtual StatutModel StatutNavigation { get; set; }
        public virtual SmartContractModel? SmartContractNavigation { get; set; }


       
    }
}