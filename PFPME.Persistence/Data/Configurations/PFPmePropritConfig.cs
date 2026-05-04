using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmePropritConfig : IEntityTypeConfiguration<PFPmeProprit>
    {
        private PFPmePropritConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeProprit> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_PROPRIT", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_PROPRIT");

            builder.HasIndex(p => p.NumFiscal)
                .HasDatabaseName("UN_NUM_FISCAL")
                .IsUnique();

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_PROPRIT");

            builder.Property(p => p.NomAbreg)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("NOM_ABREG");

            builder.Property(p => p.NomCompl)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnName("NOM_COMPL");

            builder.Property(p => p.NumFiscal)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("NUM_FISCAL");

            builder.Property(p => p.PeutGererToken)
                .HasDefaultValue(false)
                .HasColumnName("PEUT_GERER_TOKEN");

            builder.Property(p => p.IdeTypeProprit)
                .IsRequired()
                .HasColumnName("IDE_TYPE_PROPRIT");

            builder.Property(p => p.IdeSecteurActivt)
                .IsRequired()
                .HasColumnName("IDE_SECTEUR_ACTIVT");

            builder.Property(p => p.Adres)
               .HasMaxLength(250)
               .HasColumnName("ADRES");

            builder.Property(p => p.Ville)
                .HasMaxLength(100)
                .HasColumnName("VILLE");

            builder.Property(p => p.Pays)
                .HasMaxLength(50)
                .HasColumnName("PAYS");

            builder.Property(p => p.NomContact)
               .HasMaxLength(250)
               .HasColumnName("NOM_CONTACT");

            builder.Property(p => p.Email)
                .HasMaxLength(100)
                .HasColumnName("EMAIL");

            builder.Property(p => p.Site)
                .HasMaxLength(100)
                .HasColumnName("SITE");

            builder.Property(p => p.Tel)
                .HasMaxLength(20)
                .HasColumnName("TEL");

            builder.Property(p => p.DatFondn)
                .HasColumnName("DAT_FONDN");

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
            builder.HasOne(p => p.IdeTypePropritNavigation)
               .WithMany(w => w.PFPmeProprits)
               .HasForeignKey(p => p.IdeTypeProprit)
               .HasConstraintName("FK_PFPME_PROPRIT_TYPE_PROPRIT")
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.IdeSecteurActivtNavigation)
                .WithMany(w => w.PFPmeProprits)
                .HasForeignKey(p => p.IdeSecteurActivt)
                .HasConstraintName("FK_PFPME_PROPRIT_SECTEUR_ACTIVT")
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.CodStatNavigation)
                .WithMany()
                .HasForeignKey(p => p.CodStat)
                .HasConstraintName("FK_PFPME_PROPRIT_PARMT_STAT")
                .OnDelete(DeleteBehavior.NoAction);
            


        }
    }
}