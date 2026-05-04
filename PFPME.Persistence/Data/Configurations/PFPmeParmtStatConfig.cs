using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeParmtStatConfig : IEntityTypeConfiguration<PFPmeParmtStat>
    {
        private PFPmeParmtStatConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeParmtStat> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_PARMT_STAT", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_PARMT_STAT");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .IsRequired()
                .HasMaxLength(5)
                .HasColumnName("COD_STAT");

            builder.Property(p => p.ObjStat)
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnName("OBJ_STAT");

            builder.Property(p => p.LibStat)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("LIB_STAT");

            builder.Property(p => p.DesStat)
                .HasMaxLength(500)
                .HasColumnName("DES_STAT");

            builder.Property(p => p.OrdreAffch)
                .IsRequired()
                .HasColumnName("ORDRE_AFFCH");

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
        }
    }
}