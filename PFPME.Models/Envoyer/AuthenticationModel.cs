using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class AuthenticationModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
} 