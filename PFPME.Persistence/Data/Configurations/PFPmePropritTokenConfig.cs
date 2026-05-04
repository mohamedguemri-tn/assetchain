using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmePropritTokenConfig : IEntityTypeConfiguration<PFPmePropritToken>
    {
        private PFPmePropritTokenConfig() { }

        public void Configure(EntityTypeBuilder<PFPmePropritToken> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_PROPRIT_TOKEN", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_PROPRIT_TOKEN");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_PROPRIT_TOKEN");

            builder.Property(p => p.IdeProprit)
                .IsRequired()
                .HasColumnName("IDE_PROPRIT");

            builder.Property(p => p.IdeToken)
                .IsRequired()
                .HasColumnName("IDE_TOKEN");

            builder.Property(p => p.IdeFractnToken)
                .IsRequired()
                .HasColumnName("IDE_FRACTN_TOKEN");

            builder.Property(p => p.PourctDetenu)
                .IsRequired()
                .HasColumnName("POURCT_DETENU");

            builder.Property(p => p.DahAttrib)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()")
                .HasColumnName("DAH_ATTRIB");

            builder.Property(p => p.Montt)
                .HasColumnName("MONTT");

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
            builder.HasOne(p => p.IdePropritNavigation)
                .WithMany()
                .HasForeignKey(p => p.IdeProprit)
                .HasConstraintName("FK_PFPME_PROPRIT_TOKEN_PFPME_PROPRIT")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.IdeFractnTokenNavigation)
                .WithMany()
                .HasForeignKey(p => p.IdeFractnToken)
                .HasConstraintName("FK_PFPME_PROPRIT_TOKEN_FRACTN_TOKEN")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.IdeTokenNavigation)
                .WithMany()
                .HasForeignKey(p => p.IdeToken)
                .HasConstraintName("FK_PFPME_PROPRIT_FRACTN_PFPME_TOKEN")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.CodStatNavigation)
                .WithMany()
                .HasForeignKey(p => p.CodStat)
                .HasConstraintName("FK_PFPME_PROPRIT_TOKEN_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}