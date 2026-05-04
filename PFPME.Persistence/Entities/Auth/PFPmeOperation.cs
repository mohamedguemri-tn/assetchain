using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Persistence.Entities
{
    public class PFPmeOperation : Entite, IAuditableEntity
    {
        // Implementation of IEntite<int>
        public int Id { get; set; }
      
        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; } // Nullable

        // Audit
        public DateTime DahCretn { get; set; } = DateTime.UtcNow;
        public string UtilsCretn { get; set; } = "SYSTEM";
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; }
        // Relations
        public virtual ICollection<PFPmeUserOperation> UserOperations { get; set; }
    }
}