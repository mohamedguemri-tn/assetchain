namespace PFPME.Helpers.Models
{
    public interface IAuthorizableModel
    {
        bool PeutEtreVisualise { get; set; }
        bool PeutEtreModifie { get; set; }
        bool PeutEtreSupprime { get; set; }
    }
}