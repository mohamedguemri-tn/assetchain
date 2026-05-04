using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeTransActifConfig : IEntityTypeConfiguration<PFPmeTransActif>
    {
        private PFPmeTransActifConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeTransActif> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_TRANS_ACTIF", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_TRANS_ACTIF");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_TRANS_ACTIF");

            builder.Property(p => p.IdePmeActif)
                .IsRequired()
                .HasColumnName("IDE_PME_ACTIF");

            builder.Property(p => p.DahTrans)
                .IsRequired()
                .HasColumnName("DAH_TRANS");

            builder.Property(p => p.NomPartConcr)
                .HasMaxLength(250)
                .HasColumnName("NOM_PART_CONCR");

            builder.Property(p => p.Montt)
                .IsRequired()
                .HasColumnName("MONTT");

            builder.Property(p => p.DesTrans)
                .HasMaxLength(500)
                .HasColumnName("DES_TRANS");

            builder.Property(p => p.TypeTrans)
                .IsRequired()
                .HasMaxLength(5)
                .HasColumnName("TYPE_TRANS");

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
            builder.HasOne(p => p.IdePmeActifNavigation)
                .WithMany()
                .HasForeignKey(p => p.IdePmeActif)
                .HasConstraintName("FK_PFPME_TRANS_ACTIF_PME_ACTIF")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.TypeTransNavigation)
                .WithMany()
                .HasForeignKey(p => p.TypeTrans)
                .HasConstraintName("FK_PFPME_TRANS_ACTIF_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}