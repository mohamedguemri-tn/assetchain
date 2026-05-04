using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities.Bases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Persistence.Entities
{
    public class PFPMEJustificatif : Entite, IAuditableEntity
    {
        public int Id { get; set; }

        public int? ProprietaireId { get; set; }
        public PFPmeProprit? Proprietaire { get; set; }

        public string? UserId { get; set; }
        public PFPmeUser? User { get; set; }

        public string FileName { get; set; }
        public string StoredFilePath { get; set; }
        public string DocumentType { get; set; } 
        public DateTime DahCretn { get; set; } = DateTime.UtcNow;
        public string? UtilsCretn { get; set; } = "Admin";
        public DateTime? DahModfc { get; set; }
        public string? UtilsModfc { get; set; } = string.Empty;
    }
}
