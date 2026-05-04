using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PFPME.Persistence.Entities;

namespace PFPME.Persistence.Data.Configurations
{
    public class PFPmeSmartContractConfig : IEntityTypeConfiguration<PFPmeSmartContract>
    {
        private PFPmeSmartContractConfig() { }

        public void Configure(EntityTypeBuilder<PFPmeSmartContract> builder)
        {
            // Configuration de la table
            builder.ToTable("PFPME_SMART_CONTRACT", "dbo");

            // Configuration de la clé primaire
            builder.HasKey(p => p.Id)
                .HasName("PK_PFPME_SMART_CONTRACT");

            builder.HasIndex(p => p.ContractAdres)
                .HasDatabaseName("UN_CONTRACT_ADRES")
                .IsUnique();

            // Configuration des colonnes
            builder.Property(p => p.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("IDE_SMART_CONTRACT");

            builder.Property(p => p.IdeContractOrigin)
                .HasColumnName("IDE_CONTRACT_ORIGIN");

            builder.Property(p => p.ContractAdres)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("CONTRACT_ADRES");

            builder.Property(p => p.BlkChnNetwork)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("BLKCHN_NETWORK");

            builder.Property(p => p.Endpoint)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("ENDPOINT");

            builder.Property(p => p.DesContract)
                .HasMaxLength(500)
                .HasColumnName("DES_CONTRACT");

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
            /// Configurer la relation 1..1
            builder.HasOne(p => p.IdeContractOriginNavigation)
                .WithOne(o => o.IdeContractLieNavigation)
                .HasForeignKey<PFPmeSmartContract>(p => p.IdeContractOrigin)
                .HasConstraintName("FK_PFPME_SMART_CONTRACT_ORIGIN")
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}