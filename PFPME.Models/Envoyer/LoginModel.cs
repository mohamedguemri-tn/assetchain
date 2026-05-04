using PFPME.Helpers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Envoyer
{
    public class LoginModel : IAuditableModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public LoginModel(string email, string password)
        {
            Email = email;
            Password = password;
            DahCreation = DateTime.UtcNow;
            UtilsCreation = email;
        }
    }
}
