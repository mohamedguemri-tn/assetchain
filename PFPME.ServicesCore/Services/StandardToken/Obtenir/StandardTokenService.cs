using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.StandardToken.Obtenir;

namespace PFPME.ServicesCore.Services.StandardToken.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class StandardTokenService(
        ILogger<StandardTokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IStandardTokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<StandardTokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir un standard de Token par l'Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<StandardTokenModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un standard de Token avec l'Id {id}");

            var stand = await _unitOfWork.PFPmeContractStandRepository.GetByIdAsync(id, _ => _.IdeSmartContractNavigation);

            return _mapper.Map<StandardTokenModel>(stand);
        }

        /// <summary>
        /// Obtenir la liste des standards de Token par Contrat
        /// </summary>
        /// <param name="idContrat"></param>
        /// <returns></returns>
        public async Task<List<StandardTokenModel>> ObtenirParContrat(int idContrat)
        {
            _logger.LogInformation($"Obtenir la liste des standards de Token avec l'IdContrat {idContrat}");

            var stands = await _unitOfWork.PFPmeContractStandRepository.ToListAsync(_ => _.IdeSmartContract == idContrat, _ => _.IdeSmartContractNavigation);

            return _mapper.Map<List<StandardTokenModel>>(stands);
        }

        /// <summary>
        /// Obtenir la liste des standards
        /// </summary>
        /// <returns></returns>
        public async Task<List<StandardTokenModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des standards");

            var stands = await _unitOfWork.PFPmeContractStandRepository.ToListAsync(_ => _.IdeSmartContractNavigation);

            return _mapper.Map<List<StandardTokenModel>>(stands);
        }
    }
}