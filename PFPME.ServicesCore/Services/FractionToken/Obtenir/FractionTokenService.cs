using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.FractionToken.Obtenir;

namespace PFPME.ServicesCore.Services.FractionToken.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class FractionTokenService(
        ILogger<FractionTokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IFractionTokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<FractionTokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir un fraction de Token par Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>fraction de Token</returns>
        public async Task<FractionTokenModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un fraction de Token avec l'Id {id}");

            var fractn = await _unitOfWork.PFPmeFractnTokenRepository.GetByIdAsync(id,
                _ => _.IdeTokenNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<FractionTokenModel>(fractn);
        }

        /// <summary>
        /// Obtenir la liste des fractions de Token par un token
        /// </summary>
        /// <param name="idToken">Id Token</param>
        /// <returns>Liste des fractions de Token</returns>
        public async Task<List<FractionTokenModel>> ObtenirParToken(int idToken)
        {
            _logger.LogInformation($"Obtenir la liste des fraction de Token par le Token {idToken}");

            var fractns = await _unitOfWork.PFPmeFractnTokenRepository.ToListAsync(_ => _.IdeToken == idToken,
                _ => _.IdeTokenNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<List<FractionTokenModel>>(fractns);
        }

        /// <summary>
        /// Obtenir la liste des fractions
        /// </summary>
        /// <returns>Liste des fractions de Token</returns>
        public async Task<List<FractionTokenModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des fractions de Token");

            var fractns = await _unitOfWork.PFPmeFractnTokenRepository.ToListAsync(_ => _.IdeTokenNavigation, _ => _.CodStatNavigation);

            return _mapper.Map<List<FractionTokenModel>>(fractns);
        }
    }
}