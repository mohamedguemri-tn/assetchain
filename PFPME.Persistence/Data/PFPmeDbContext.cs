using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using PFPME.Helpers.Persistence;
using PFPME.Persistence.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace PFPME.Persistence.Data
{
    public class PFPmeDbContext : IdentityDbContext<PFPmeUser,PFPmeRole,
        string,PFPmeUserClaim,PFPmeUserRole,PFPmeUserLogin,PFPmeRoleClaim,PFPmeUserToken>
    {
        public PFPmeDbContext(DbContextOptions<PFPmeDbContext> options) : base(options) { }

        public DbSet<PFPmeTypeActif> PFPmeTypeActifs { get; set; }
        public DbSet<PFPmeParmtBlkChn> PFPmeParmtBlkChns { get; set; }
        public DbSet<PFPmeParmtStat> PFPmeParmtStats { get; set; }
        public DbSet<PFPmeTypeProprit> PFPmeTypeProprits { get; set; }
        public DbSet<PFPmeSecteurActivt> PFPmeSecteurActivts { get; set; }
        public DbSet<PFPmeContractStand> PFPmeContractStands { get; set; }
        public DbSet<PFPmeProprit> PFPmeProprits { get; set; }
        public DbSet<PFPmeSmartContract> PFPmeSmartContracts { get; set; }
        public DbSet<PFPmeActif> PFEPmeActifs { get; set; }
        public DbSet<PFPmeTransActif> PFPmeTransActifs { get; set; }
        public DbSet<PFPmeToken> PFPmeTokens { get; set; }
        public DbSet<PFPmeFractnmntToken> PFPmeFractnmntTokens { get; set; }
        public DbSet<PFPmeFractnToken> PFPmeFractnTokens { get; set; }
        public DbSet<PFPmePropritToken> PFPmePropritTokens { get; set; }
        public DbSet<PFPmeUser> Users { get; set; }
        public DbSet<PFPMEJustificatif> Justificatifs { get; set; }




        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            //IgnoreNotMappedAttribute();
            //UpdateAuditableProperty();
            return base.SaveChangesAsync(cancellationToken);
        }


    /*    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            IgnoreNotMappedAttribute();
            UpdateAuditableProperty();
            return base.SaveChangesAsync(cancellationToken);
        }*/

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            //IgnoreNotMappedAttribute();
            //UpdateAuditableProperty();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("name=ConnectionStrings:ConnexionApplicative");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Applique toutes les configurations de l'assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PFPmeDbContext).Assembly);
        }

        /* private void UpdateAuditableProperty()
        {
            var entities = from e in ChangeTracker.Entries()
                           where e.State == EntityState.Added
                                || e.State == EntityState.Modified
                           select e;

            foreach (var entity in entities)
            {
                if (entity.Entity is IAuditableEntity)
                {
                    if (entity.State == EntityState.Added)
                    {
                        ((IAuditableEntity)entity.Entity).DahCretn = DateTime.Now;
                    }

                    if (entity.State == EntityState.Modified)
                    {
                        ((IAuditableEntity)entity.Entity).DahModfc = DateTime.Now;
                    }
                }
            }
        }

        private void IgnoreNotMappedAttribute()
        {
            foreach (var entity in ChangeTracker.Entries().Where(a => a.State != EntityState.Unchanged))
            {
                var type = entity.Entity.GetType();
                NotMappedAttribute notMappedAttribute = (NotMappedAttribute)Attribute.GetCustomAttribute(type, typeof(NotMappedAttribute));

                if (notMappedAttribute != null)
                {
                    entity.State = EntityState.Unchanged;
                }
            }
        } */
    }
}

