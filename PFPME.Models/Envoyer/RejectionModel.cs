using PFPME.Helpers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Envoyer
{
    public class RejectionModel : IAuditableModel
    {

        public string reason { get; set; }

        public DateTime DahCreation { get; set; }
        public string? UtilsCreation { get; set; }

        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public RejectionModel(string reason, string utilsCreation)
        {
            reason = reason;

            DahCreation = DateTime.UtcNow;
            UtilsCreation = utilsCreation;

            DahModification = null;
            UtilsModification = string.Empty;
        }

        public RejectionModel() { }
    }
}
