using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Persistence.Entities
{
    public class PFPmeRoleClaim : IdentityRoleClaim<string>
    {
        public PFPmeRole Role { get; set; }
    }
 
}
