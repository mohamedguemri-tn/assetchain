using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Persistence.Entities
{
    public class PFPmeRole : IdentityRole
    {
        public PFPmeRole() : base() { }

        public PFPmeRole(string roleName) : base(roleName) { }
        public ICollection<PFPmeUserRole> UserRoles { get; set; }
        public ICollection<PFPmeRoleClaim> RoleClaims { get; set; }
    }
   
}
