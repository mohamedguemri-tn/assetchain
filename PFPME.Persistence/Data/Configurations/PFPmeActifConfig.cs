using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeActifConfig : IEntityTypeConfiguration<PFPmeActif>
    {
        private PFPmeActifConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeActif> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_PME_ACTIF", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_PME_ACTIF");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_PME_ACTIF");

            builder.Property(p => p.IdePme)
                .IsRequired()
                .HasColumnName("IDE_PME");

            builder.Property(p => p.IdeGarnt)
                .IsRequired()
                .HasColumnName("IDE_GARNT");

            builder.Property(p => p.IdeTypeActif)
                .IsRequired()
                .HasColumnName("IDE_TYPE_ACTIF");

            builder.Property(p => p.IdeSmartContract)
                .HasColumnName("IDE_SMART_CONTRACT");

            builder.Property(p => p.NomActif)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnName("NOM_ACTIF");

            builder.Property(p => p.DesActif)
                .HasMaxLength(500)
                .HasColumnName("DES_ACTIF");

            builder.Property(p => p.DatAcqis)
                .HasColumnName("DAT_ACQIS");

            builder.Property(p => p.NbrUnite)
                .HasDefaultValue(1)
                .HasColumnName("NBR_UNITE");

            builder.Property(p => p.ValUnitr)
                .IsRequired()
                .HasColumnName("VAL_UNITR");

            builder.Property(p => p.Locls)
                .HasMaxLength(250)
                .HasColumnName("LOCLS");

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
            builder.HasOne(p => p.IdePmeNavigation)
                .WithMany(m => m.PFPmeActifs)
                .HasForeignKey(p => p.IdePme)
                .HasConstraintName("FK_PFPME_PME_ACTIF_PME")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.IdeGarntNavigation)
                .WithMany(m => m.PFPmeGarantActifs)
                .HasForeignKey(p => p.IdeGarnt)
                .HasConstraintName("FK_PFPME_PME_ACTIF_GARNT")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.IdeTypeActifNavigation)
                .WithMany()
                .HasForeignKey(p => p.IdeTypeActif)
                .HasConstraintName("FK_PFPME_PME_ACTIF_TYPE_ACTIF")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.CodStatNavigation)
                .WithMany()
                .HasForeignKey(p => p.CodStat)
                .HasConstraintName("FK_PFPME_PME_ACTIF_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.IdeSmartContractNavigation)
               .WithMany(m => m.PFPmeActifs)
               .HasForeignKey(p => p.IdeSmartContract)
               .HasConstraintName("FK_PFPME_PME_ACTIF_SMART_CONTRACT")
               .OnDelete(DeleteBehavior.NoAction);



        }
    }
}