using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeFractnTokenConfig : IEntityTypeConfiguration<PFPmeFractnToken>
    {
        private PFPmeFractnTokenConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeFractnToken> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_FRACTN_TOKEN", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_FRACTN_TOKEN");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_FRACTN_TOKEN");

            builder.Property(p => p.IdeToken)
                .IsRequired()
                .HasColumnName("IDE_TOKEN");

            builder.Property(p => p.NumUnite)
                .IsRequired()
                .HasColumnName("NUM_UNITE");

            builder.Property(p => p.ValUnitr)
                .IsRequired()
                .HasColumnName("VAL_UNITR");

            builder.Property(p => p.BlkChnAdres)
                .HasMaxLength(255)
                .HasColumnName("BLKCHN_ADRES");

            builder.Property(p => p.TransHash)
                .HasMaxLength(255)
                .HasColumnName("TRANS_HASH");

            builder.Property(p => p.DesFractn)
                .HasColumnName("DES_FRACTN");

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
            builder.HasOne(p => p.IdeTokenNavigation)
                .WithMany(m => m.PFPmeFractnTokens)
                .HasForeignKey(p => p.IdeToken)
                .HasConstraintName("FK_PFPME_FRACTN_TOKEN_PFPME_TOKEN")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.CodStatNavigation)
                .WithMany()
                .HasForeignKey(p => p.CodStat)
                .HasConstraintName("FK_PFPME_FRACTN_TOKEN_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}