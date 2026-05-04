using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Token.Obtenir;

namespace PFPME.ServicesCore.Services.Token.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class TokenService(
        ILogger<TokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ITokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<TokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir un Token par Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Token</returns>
        public async Task<TokenModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un Token avec l'Id {id}");

            var token = await _unitOfWork.PFPmeTokenRepository.GetByIdAsync(id, _ => _.IdeSmartContractNavigation);

            return _mapper.Map<TokenModel>(token);
        }

        /// <summary>
        /// Obtenir la liste des Tokens
        /// </summary>
        /// <returns>Liste des Tokens</returns>
        public async Task<List<TokenModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des Tokens");

            var tokens = await _unitOfWork.PFPmeTokenRepository.ToListAsync(_ => _.IdeSmartContractNavigation);

            return _mapper.Map<List<TokenModel>>(tokens);
        }
    }
}