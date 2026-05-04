using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeParmtBlkChnConfig : IEntityTypeConfiguration<PFPmeParmtBlkChn>
    {
        private PFPmeParmtBlkChnConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeParmtBlkChn> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_PARMT_BLKCHN", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_PARMT_BLKCHN");

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_PARAM_BLKCHN");

            builder.Property(p => p.ObjGroup)
                .HasMaxLength(5)
                .HasColumnName("OBJ_GROUP");

            builder.Property(p => p.ParamKey)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("PARAM_KEY");

            builder.Property(p => p.ParamValue)
                .IsRequired()
                .HasMaxLength(250)
                .HasColumnName("PARAM_VALUE");

            builder.Property(p => p.DesParam)
                .HasColumnName("DES_PARAM");
        }
    }
}