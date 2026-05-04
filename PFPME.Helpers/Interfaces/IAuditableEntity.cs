namespace PFPME.Helpers.Persistence
{
    public interface IAuditableEntity
    {
        DateTime DahCretn { get; set; }

        string UtilsCretn { get; set; }

        DateTime? DahModfc { get; set; }

        string? UtilsModfc { get; set; }
    }
}