using PFPME.Helpers.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Obtenir
{
    public class TypeActifModel : IAuditableModel, IAuthorizableModel
    {
        public int Id { get; set; }

        [DisplayName("Code")]
        [Required(ErrorMessage = "Le champ « Code » est obligatoire.")]
        public required string Code { get; set; }

        [DisplayName("Libelle")]
        [Required(ErrorMessage = "Le champ « Libelle » est obligatoire.")]
        public required string Libelle { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }

        [DisplayName("Objet")]
        [Required(ErrorMessage = "Le champ « Objet » est obligatoire.")]
        public required string ObjetGroup { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public bool PeutEtreVisualise { get; set; }
        public bool PeutEtreModifie { get; set; }
        public bool PeutEtreSupprime { get; set; }
        //public string LibObjetGroup => ObjetGroupNavigation.Libelle;

        public virtual required StatutModel ObjetGroupNavigation { get;set; }
    }
}