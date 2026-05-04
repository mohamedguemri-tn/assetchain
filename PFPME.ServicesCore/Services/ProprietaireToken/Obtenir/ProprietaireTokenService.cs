using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Obtenir;

namespace PFPME.ServicesCore.Services.ProprietaireToken.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class ProprietaireTokenService(
        ILogger<ProprietaireTokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IProprietaireTokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<ProprietaireTokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir un proprietaire de Token par Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>ProprietaireToken</returns>
        public async Task<ProprietaireTokenModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un proprietaire de Token avec l'Id {id}");

            var propritToken = await _unitOfWork.PFPmePropritTokenRepository.GetByIdAsync(id,
                _ => _.IdePropritNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeTokenNavigation,
                _ => _.IdeFractnTokenNavigation);

            return _mapper.Map<ProprietaireTokenModel>(propritToken);
        }

        /// <summary>
        /// Obtenir la liste des proprietaires de Token par la fraction
        /// </summary>
        /// <param name="idFraction">Id Fraction</param>
        /// <returns>ProprietaireTokens</returns>
        public async Task<List<ProprietaireTokenModel>> ObtenirParFraction(int idFraction)
        {
            _logger.LogInformation($"Obtenir la liste des proprietaires de Token par la fraction {idFraction}");

            var propritTokens = await _unitOfWork.PFPmePropritTokenRepository.ToListAsync(_ => _.IdeFractnToken == idFraction,
                _ => _.IdePropritNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeTokenNavigation,
                _ => _.IdeFractnTokenNavigation);

            return _mapper.Map<List<ProprietaireTokenModel>>(propritTokens);
        }

        /// <summary>
        /// Obtenir la liste des proprietaires de Token par le Token
        /// </summary>
        /// <param name="idToken">Id Token</param>
        /// <returns>ProprietaireTokens</returns>
        public async Task<List<ProprietaireTokenModel>> ObtenirParToken(int idToken)
        {
            _logger.LogInformation($"Obtenir la liste des proprietaires de Token par le Token {idToken}");

            var propritTokens = await _unitOfWork.PFPmePropritTokenRepository.ToListAsync(_ => _.IdeToken == idToken,
                _ => _.IdePropritNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeTokenNavigation,
                _ => _.IdeFractnTokenNavigation);

            return _mapper.Map<List<ProprietaireTokenModel>>(propritTokens);
        }

        /// <summary>
        /// Obtenir la liste des proprietaires de Token
        /// </summary>
        /// <returns>ProprietaireTokens</returns>
        public async Task<List<ProprietaireTokenModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des proprietaires de Token");

            var propritTokens = await _unitOfWork.PFPmePropritTokenRepository.ToListAsync();

            return _mapper.Map<List<ProprietaireTokenModel>>(propritTokens);
        }
    }
}