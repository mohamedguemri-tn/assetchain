using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Envoyer.User
{
  
    public class UpdateUserRequest
    {
        [EmailAddress, MaxLength(100)]
        public string NewEmail { get; set; }

        [MinLength(8), MaxLength(100)]
        public string NewPassword { get; set; }

        public int? NewProprietaireId { get; set; }
    }
}
