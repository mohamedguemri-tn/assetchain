using System.ComponentModel.DataAnnotations.Schema;

namespace PFPME.Persistence.Entities
{
    public class PFPmeUserOperation
    {
        public int UserId { get; set; }
        public int OperationId { get; set; }

        [ForeignKey("UserId")]
        public virtual PFPmeUser User { get; set; } = null!; // Navigation property non-nullable

        [ForeignKey("OperationId")]
        public virtual PFPmeOperation Operation { get; set; } = null!; // Navigation property non-nullable
    }
}
