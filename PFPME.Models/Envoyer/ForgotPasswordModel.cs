using PFPME.Helpers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Envoyer
{
    public class ForgotPasswordModel : IAuditableModel
    {

        public string Email { get; set; }


        public DateTime DahCreation { get; set; }
        public string? UtilsCreation { get; set; }

        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public ForgotPasswordModel(string Email, string utilsCreation)
        {
            Email = Email;

            DahCreation = DateTime.UtcNow;
            UtilsCreation = utilsCreation;

            DahModification = null;
            UtilsModification = string.Empty;
        }

        public ForgotPasswordModel() { }
    }
}
