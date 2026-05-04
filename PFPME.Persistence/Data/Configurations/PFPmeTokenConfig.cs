using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeTokenConfig : IEntityTypeConfiguration<PFPmeToken>
    {
        private PFPmeTokenConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeToken> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_TOKEN", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_TOKEN");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_TOKEN");

            builder.Property(p => p.IdeSmartContract)
                .IsRequired()
                .HasColumnName("IDE_SMART_CONTRACT");

            builder.Property(p => p.ValPourctActif)
                .IsRequired()
                .HasColumnName("VAL_POURCT_ACTIF");

            builder.Property(p => p.ValToken)
                .IsRequired()
                .HasColumnName("VAL_TOKEN");

            builder.Property(p => p.TokenUri)
                .HasMaxLength(255)
                .HasColumnName("TOKEN_URI");

            builder.Property(p => p.BlkChnAdres)
                .HasMaxLength(255)
                .HasColumnName("BLKCHN_ADRES");

            builder.Property(p => p.CodStat)
                .HasMaxLength(5)
                .HasColumnName("COD_STAT");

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
                .WithMany()
                .HasForeignKey(p => p.IdeSmartContract)
                .HasConstraintName("FK_PFPME_TOKEN_SMART_CONTRACT")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.CodStatNavigation)
                .WithMany()
                .HasForeignKey(p => p.CodStat)
                .HasConstraintName("FK_PFPME_TOKEN_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}