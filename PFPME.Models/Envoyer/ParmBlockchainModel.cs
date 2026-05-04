namespace PFPME.Models.Envoyer
{
    public class ParmBlockchainModel
    {
        public int Id { get; set; }
        public required string ObjetGroup { get; set; }
        public required string Cle { get; set; }
        public required string Valeur { get; set; }
        public string? Description { get; set; }
    }
}