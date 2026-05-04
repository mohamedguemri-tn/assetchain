using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Envoyer.User
{
    public class CreateUserInput
    {
        [Required] public string UserName { get; set; }
        [Required][EmailAddress] public string Email { get; set; }
        [Required][MinLength(6)] public string Password { get; set; }
        public int? ProprietaireId { get; set; } // Optionnel
    }
}
