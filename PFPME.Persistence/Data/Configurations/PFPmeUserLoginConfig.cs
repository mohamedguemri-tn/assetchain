using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;


namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeUserLoginConfig : IEntityTypeConfiguration<PFPmeUserLogin>
    {
        public void Configure(EntityTypeBuilder<PFPmeUserLogin> builder)
        {
            builder.ToTable("PFPME_USER_LOGINS");
        }
    }
}
