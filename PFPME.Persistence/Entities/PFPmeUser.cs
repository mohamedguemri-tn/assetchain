using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Reflection.Metadata;

namespace PFPME.Persistence.Entities
{
    public class PFPmeUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly Birthday { get; set; }

        public bool IsApproved { get; set; } = false; 

        public DateTime createdAt { get; set; } = DateTime.Now;
        public DateTime approvedAt { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public int? PFPmePropritId { get; set; }

        public virtual PFPmeProprit? PFPmeProprit { get; set; }

        public bool IsProprietaire { get; set; }

        public ICollection<PFPMEJustificatif> Justificatifs { get; set; } = new List<PFPMEJustificatif>();



        public ICollection<PFPmeUserClaim> Claims { get; set; } = new List<PFPmeUserClaim>();

        public ICollection<PFPmeUserRole> UserRoles { get; set; } = new List<PFPmeUserRole>();

        public ICollection<PFPmeUserLogin> UserLogins { get; set; } = new List<PFPmeUserLogin>();

        public ICollection<PFPmeUserToken> UserTokens { get; set; } = new List<PFPmeUserToken>();
    }
}
