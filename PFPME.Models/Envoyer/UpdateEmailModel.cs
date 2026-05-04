using PFPME.Helpers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Envoyer
{
    public class UpdateEmailModel : IAuditableModel
    {
        public string UserId { get; set; }
        public string NewEmail { get; set; }
        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;
    }
}
