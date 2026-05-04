using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeTypePropritConfig : IEntityTypeConfiguration<PFPmeTypeProprit>
    {
        private PFPmeTypePropritConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeTypeProprit> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_TYPE_PROPRIT", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_TYPE_PROPRIT");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_TYPE_PROPRIT");

            builder.Property(p => p.CodProprit)
                .IsRequired()
                .HasMaxLength(5)
                .HasColumnName("COD_PROPRIT");

            builder.Property(p => p.LibProprit)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnName("LIB_PROPRIT");

            builder.Property(p => p.PeutGererActif)
                .HasDefaultValue(false)
                .HasColumnName("PEUT_GERER_ACTIF");

            builder.Property(p => p.DesProprit)
                .HasMaxLength(500)
                .HasColumnName("DES_PROPRIT");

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