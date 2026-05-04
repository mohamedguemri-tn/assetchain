using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PFPME.Helpers;
using PFPME.Helpers.Enums;
using PFPME.Persistence.Data;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.Persistence.Repositories;
using System;
using System.Threading.Tasks;

namespace PFPME.Persistence.UnitOfWork
{
    /// <summary>
    /// Implementation of the Unit of Work pattern for managing database operations
    /// </summary>
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly PFPmeDbContext _context;
        private readonly UserManager<PFPmeUser> _userManager;
        private readonly RoleManager<PFPmeRole> _roleManager;

       // private IIdentityRepository<PFPmeUser, PFPmeRole, PFPmeUserRole, PFPmeUserOperation, int> _identityRepository;
        private IRepository<PFPmeParmtBlkChn> _pfpmeParmtBlkChnRepository;
        private IRepository<PFPmeParmtStat> _pfpmeParmtStatRepository;
        // Add similar private fields for other repositories...

        public UnitOfWork(
            PFPmeDbContext context,
            UserManager<PFPmeUser> userManager,
            RoleManager<PFPmeRole> roleManager)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
        }

        #region Repository Properties
        public IRepository<PFPmeParmtBlkChn> PFPmeParmtBlkChnRepository =>
            _pfpmeParmtBlkChnRepository ??= new Repository<PFPmeParmtBlkChn>(_context);

        public IRepository<PFPmeParmtStat> PFPmeParmtStatRepository =>
            _pfpmeParmtStatRepository ??= new Repository<PFPmeParmtStat>(_context);

        public IRepository<PFPmeTypeActif> PFPmeTypeActifRepository =>
            new Repository<PFPmeTypeActif>(_context);

        public IRepository<PFPmeTypeProprit> PFPmeTypePropritRepository =>
            new Repository<PFPmeTypeProprit>(_context);

        public IRepository<PFPmeSecteurActivt> PFPmeSecteurActivtRepository =>
            new Repository<PFPmeSecteurActivt>(_context);

        public IRepository<PFPmeProprit> PFPmePropritRepository =>
            new Repository<PFPmeProprit>(_context);

        public IRepository<PFPmeActif> PFPmeActifRepository =>
            new Repository<PFPmeActif>(_context);

        public IRepository<PFPmeTransActif> PFPmeTransActifRepository =>
            new Repository<PFPmeTransActif>(_context);

        public IRepository<PFPmeSmartContract> PFPmeSmartContractRepository =>
            new Repository<PFPmeSmartContract>(_context);

        public IRepository<PFPmeContractStand> PFPmeContractStandRepository =>
            new Repository<PFPmeContractStand>(_context);

        public IRepository<PFPmeToken> PFPmeTokenRepository =>
            new Repository<PFPmeToken>(_context);

        public IRepository<PFPmeFractnmntToken> PFPmeFractnmntTokenRepository =>
            new Repository<PFPmeFractnmntToken>(_context);

        public IRepository<PFPmeFractnToken> PFPmeFractnTokenRepository =>
            new Repository<PFPmeFractnToken>(_context);

        public IRepository<PFPmePropritToken> PFPmePropritTokenRepository =>
            new Repository<PFPmePropritToken>(_context);

        public IRepository<PFPMEJustificatif> PFPMEJustificatifRepository =>
             new Repository<PFPMEJustificatif>(_context);

        /*   public IIdentityRepository<PFPmeUser, PFPmeRole, PFPmeUserRole, PFPmeUserOperation, int> IdentityRepository =>
                new IdentityRepository<PFPmeUser, PFPmeRole, PFPmeUserRole, PFPmeUserOperation,int>(
                   _userManager,
                   _roleManager,
                   _context);*/
        #endregion

        #region Unit of Work Methods
        public async Task<DbResult> SaveChangesAsyncExceptionHandler()
        {
            try
            {
                await _context.SaveChangesAsync();
                return DbResult.SUCCES;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                             sqlEx.Number == Constante.SqlServerViolationOfUniqueConstraint)
            {
                return DbResult.UNIQUE_CONSTRAINT_VIOLATION;
            }
            catch
            {
                return DbResult.ERROR;
            }
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context?.Dispose();
            }
        }
        #endregion
    }
}