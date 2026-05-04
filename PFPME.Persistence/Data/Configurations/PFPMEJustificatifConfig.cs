using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPMEJustificatifConfig : IEntityTypeConfiguration<PFPMEJustificatif>
    {
        public void Configure(EntityTypeBuilder<PFPMEJustificatif> builder)
        {
            builder.ToTable("PFPME_JUSTIFICATIF", "dbo");

            builder.HasOne(j => j.Proprietaire)
                .WithMany(p => p.Justificatifs)
                .HasForeignKey(j => j.ProprietaireId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(j => j.User)
                    .WithMany(u => u.Justificatifs)
                    .HasForeignKey(j => j.UserId)
                    .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
