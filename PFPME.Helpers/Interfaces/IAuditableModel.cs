namespace PFPME.Helpers.Models
{
    public interface IAuditableModel
    {
        DateTime DahCreation { get; set; }

        string UtilsCreation { get; set; }

        DateTime? DahModification { get; set; }

        string? UtilsModification { get; set; }
    }
}