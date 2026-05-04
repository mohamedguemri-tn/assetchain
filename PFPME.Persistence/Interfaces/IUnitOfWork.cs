using PFPME.Helpers.Enums;
using PFPME.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace PFPME.Persistence.Interfaces
{
    /// <summary>
    /// Interface qui permet d'implémenter le Pattern "Unit Of Work".
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Existing repositories
        IRepository<PFPmeParmtBlkChn> PFPmeParmtBlkChnRepository { get; }
        IRepository<PFPmeParmtStat> PFPmeParmtStatRepository { get; }
        IRepository<PFPmeTypeActif> PFPmeTypeActifRepository { get; }
        IRepository<PFPmeTypeProprit> PFPmeTypePropritRepository { get; }
        IRepository<PFPmeSecteurActivt> PFPmeSecteurActivtRepository { get; }
        IRepository<PFPmeProprit> PFPmePropritRepository { get; }

        IRepository<PFPmeActif> PFPmeActifRepository { get; }
        IRepository<PFPmeTransActif> PFPmeTransActifRepository { get; }
        IRepository<PFPmeSmartContract> PFPmeSmartContractRepository { get; }
        IRepository<PFPmeContractStand> PFPmeContractStandRepository { get; }
        IRepository<PFPmeToken> PFPmeTokenRepository { get; }
        IRepository<PFPmeFractnmntToken> PFPmeFractnmntTokenRepository { get; }
        IRepository<PFPmeFractnToken> PFPmeFractnTokenRepository { get; }
        IRepository<PFPmePropritToken> PFPmePropritTokenRepository { get; }
        IRepository<PFPMEJustificatif> PFPMEJustificatifRepository { get; }

        // Identity repositories

        /* IIdentityRepository<PFPmeUser, PFPmeRole, PFPmeUserRole, PFPmeUserOperation, int>
                  IdentityRepository
              { get; }*/
        /// <summary>
        /// Méthode qui permet de faire la sauvegarde des entités dans la base de données.
        /// </summary>
        /// <returns>Le nombre d'entités sauvegardées dans la base de données.</returns>
        Task<DbResult> SaveChangesAsyncExceptionHandler();

        /// <summary>
        /// Méthode qui permet de faire la sauvegarde des entités dans la base de données.
        /// </summary>
        /// <returns>Le nombre d'entités sauvegardées dans la base de données.</returns>
        Task<int> SaveChangesAsync();
    }
}