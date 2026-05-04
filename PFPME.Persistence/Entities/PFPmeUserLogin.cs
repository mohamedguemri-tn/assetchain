using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Persistence.Entities
{
    public class PFPmeUserLogin : IdentityUserLogin<string>
    {
        public PFPmeUser User { get; set; }
    }

}
