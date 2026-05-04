using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeSecteurActivtConfig : IEntityTypeConfiguration<PFPmeSecteurActivt>
    {
        private PFPmeSecteurActivtConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeSecteurActivt> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_SECTEUR_ACTIVT", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_SECTEUR_ACTIVT");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_SECTEUR_ACTIVT");

            builder.Property(p => p.CodSecteur)
                .IsRequired()
                .HasMaxLength(5)
                .HasColumnName("COD_SECTEUR");

            builder.Property(p => p.LibSecteur)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnName("LIB_SECTEUR");

            builder.Property(p => p.DesSecteur)
                .HasMaxLength(500)
                .HasColumnName("DES_SECTEUR");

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
            builder.HasOne(p => p.CodStatNavigation)
                .WithMany()
                .HasForeignKey(p => p.CodStat)
                .HasConstraintName("FK_PFPME_SECTEUR_ACTIVT_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}