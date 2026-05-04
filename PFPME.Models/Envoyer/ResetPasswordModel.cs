using PFPME.Helpers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Envoyer
{
    public class ResetPasswordModel : IAuditableModel
    {
        public string UserId { get; set; }
        public string Token { get; set; }

        public string NewPassword { get; set; }

        public DateTime DahCreation { get; set; }
        public string? UtilsCreation { get; set; }

        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public ResetPasswordModel(string userId, string token, string newPassword, string utilsCreation)
        {
            UserId = userId;
            Token = token;
            NewPassword = newPassword;

            DahCreation = DateTime.UtcNow;
            UtilsCreation = utilsCreation;

            DahModification = null;
            UtilsModification = string.Empty;
        }

        public ResetPasswordModel() { }
    }
}
