using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeRoleClaimConfig : IEntityTypeConfiguration<PFPmeRoleClaim>
    {
        public void Configure(EntityTypeBuilder<PFPmeRoleClaim> builder)
        {
            builder.ToTable("PFPME_ROLE_CLAIMS");
        }
    }


}
