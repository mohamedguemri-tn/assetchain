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
    public class PFPmeUserConfig : IEntityTypeConfiguration<PFPmeUser>
    {
        public void Configure(EntityTypeBuilder<PFPmeUser> builder)
        {

            builder.ToTable("PFPME_USERS");


            builder.HasMany(e => e.Claims)
                .WithOne(e => e.User)
                .HasForeignKey(uc => uc.UserId)
                .IsRequired();

            builder.HasMany(e => e.UserLogins)
                .WithOne(e => e.User)
                .HasForeignKey(ul => ul.UserId)
                .IsRequired();

            builder.HasMany(e => e.UserTokens)
                .WithOne(e => e.User)
                .HasForeignKey(ut => ut.UserId)
                .IsRequired();

            builder.HasMany(e => e.UserRoles)
                .WithOne(e => e.User)
                .HasForeignKey(ur => ur.UserId)
                .IsRequired();


            builder.HasOne(u => u.PFPmeProprit)
                    .WithMany(p => p.Users)
                    .HasForeignKey(u => u.PFPmePropritId)
                    .OnDelete(DeleteBehavior.SetNull);
        }

    }
}
