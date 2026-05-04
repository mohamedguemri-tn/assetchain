using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeUserClaimConfig : IEntityTypeConfiguration<PFPmeUserClaim>
    {
        public void Configure(EntityTypeBuilder<PFPmeUserClaim> builder)
        {
            builder.ToTable("PFPME_USER_CLAIMS");
        }
    }
}
