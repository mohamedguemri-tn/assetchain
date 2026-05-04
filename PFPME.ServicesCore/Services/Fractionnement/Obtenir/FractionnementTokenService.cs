using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Fractionnement.Obtenir;

namespace PFPME.ServicesCore.Services.Fractionnement.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class FractionnementTokenService(
        ILogger<FractionnementTokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IFractionnementTokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<FractionnementTokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir un fractionnement d'un Token avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Fractionnement</returns>
        public async Task<FractionnementTokenModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un actif avec l'Id {id}");

            var fractnmnt = await _unitOfWork.PFPmeFractnmntTokenRepository.GetByIdAsync(id, _ => _.IdeTokenNavigation);

            return _mapper.Map<FractionnementTokenModel>(fractnmnt);
        }

        /// <summary>
        /// Obtenir la liste des fractionnements par un Token
        /// </summary>
        /// <param name="idToken">Id Token</param>
        /// <returns>Liste Fractionnement</returns>
        public async Task<List<FractionnementTokenModel>> ObtenirParToken(int idToken)
        {
            _logger.LogInformation($"Obtenir la liste des actifs par le garant {idToken}");

            var fractnmnts = await _unitOfWork.PFPmeFractnmntTokenRepository.ToListAsync(_ => _.IdeToken == idToken, _ => _.IdeTokenNavigation);

            return _mapper.Map<List<FractionnementTokenModel>>(fractnmnts);
        }

        /// <summary>
        /// Obtenir la liste des fractionnements
        /// </summary>
        /// <returns>Liste Fractionnement</returns>
        public async Task<List<FractionnementTokenModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des actifs");

            var fractnmnts = await _unitOfWork.PFPmeFractnmntTokenRepository.ToListAsync(_ => _.IdeTokenNavigation);

            return _mapper.Map<List<FractionnementTokenModel>>(fractnmnts);
        }
    }
}