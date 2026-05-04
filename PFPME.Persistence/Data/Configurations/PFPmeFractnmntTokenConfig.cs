using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeFractnmntTokenConfig : IEntityTypeConfiguration<PFPmeFractnmntToken>
    {
        private PFPmeFractnmntTokenConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeFractnmntToken> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_FRACTNMNT_TOKEN", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_FRACTNMNT_TOKEN");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_FRACTNMNT_TOKEN");

            builder.Property(p => p.IdeToken)
                .IsRequired()
                .HasColumnName("IDE_TOKEN");

            builder.Property(p => p.NbrUnite)
                .IsRequired()
                .HasColumnName("NBR_UNITE");

            builder.Property(p => p.ValUnitr)
                .IsRequired()
                .HasColumnName("VAL_UNITR");

            builder.Property(p => p.DahCretn)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("DAH_CRETN");

            builder.Property(p => p.UtilsCretn)
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnName("UTILS_CRETN");

            builder.Property(p => p.DahModfc)
                .HasColumnName("DAH_MODFC");

            builder.Property(p => p.UtilsModfc)
                .HasMaxLength(30)
                .HasColumnName("UTILS_MODFC");

            // Configuration des relations
            builder.HasOne(p => p.IdeTokenNavigation)
                .WithMany()
                .HasForeignKey(p => p.IdeToken)
                .HasConstraintName("FK_PFPME_FRACTNMNT_TOKEN_PFPME_TOKEN")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}