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
    public class PFPmeUserRoleConfig : IEntityTypeConfiguration<PFPmeUserRole>
    {
        public void Configure(EntityTypeBuilder<PFPmeUserRole> builder)
        {
            builder.ToTable("PFPME_USER_ROLES");

            builder.HasKey(x => new { x.UserId, x.RoleId });
        }
    }
}
