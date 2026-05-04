using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;


namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeUserTokenConfig : IEntityTypeConfiguration<PFPmeUserToken>
    {
        public void Configure(EntityTypeBuilder<PFPmeUserToken> builder)
        {
            builder.ToTable("PFPME_USER_TOKENS");
        }
    }
}
