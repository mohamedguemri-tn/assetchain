using System.ComponentModel;

namespace PFPME.Models.Obtenir
{
    public class ParmBlockchainModel
    {
        public int Id { get; set; }

        [DisplayName("Objet de regroupement")]
        public required string ObjetGroup { get; set; }

        [DisplayName("Clé")]
        public required string Cle { get; set; }

        [DisplayName("Valeur")]
        public required string Valeur { get; set; }

        [DisplayName("Description")]
        public string? Description { get; set; }
    }
}