using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeTypeActifConfig : IEntityTypeConfiguration<PFPmeTypeActif>
    {
        private PFPmeTypeActifConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeTypeActif> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_TYPE_ACTIF", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_TYPE_ACTIF");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_TYPE_ACTIF");

            builder.Property(p => p.CodType)
                .IsRequired()
                .HasMaxLength(5)
                .HasColumnName("COD_TYPE");

            builder.Property(p => p.LibType)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnName("LIB_TYPE");

            builder.Property(p => p.DesType)
                .HasMaxLength(500)
                .HasColumnName("DES_TYPE");

            builder.Property(p => p.ObjType)
                .HasMaxLength(5)
                .HasColumnName("OBJ_TYPE");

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
            builder.HasOne(p => p.ObjTypeNavigation)
                .WithMany()
                .HasForeignKey(p => p.ObjType)
                .HasConstraintName("FK_PFPME_TYPE_ACTIF_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}