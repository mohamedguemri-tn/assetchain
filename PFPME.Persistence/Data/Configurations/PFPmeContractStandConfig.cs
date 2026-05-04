using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeContractStandConfig : IEntityTypeConfiguration<PFPmeContractStand>
    {
        private PFPmeContractStandConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeContractStand> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_CONTRACT_STAND", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_CONTRACT_STAND");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_CONTRACT_STAND");

            builder.Property(p => p.IdeSmartContract)
                .IsRequired()
                .HasColumnName("IDE_SMART_CONTRACT");

            builder.Property(p => p.TokenStandard)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("TOKEN_STANDARD");

            builder.Property(p => p.DesStandard)
                .HasMaxLength(500)
                .HasColumnName("DES_STANDARD");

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
            builder.HasOne(p => p.IdeSmartContractNavigation)
                .WithMany(m => m.PFPmeContractStands)
                .HasForeignKey(p => p.IdeSmartContract)
                .HasConstraintName("FK_PFPME_CONTRACT_SD_SMART_CONTRACT")
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}