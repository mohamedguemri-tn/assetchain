using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.SmartContract.Obtenir;

namespace PFPME.ServicesCore.Services.SmartContract.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class SmartContractService(
        ILogger<SmartContractService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ISmartContractService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<SmartContractService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir un smart contract par l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>SmartContract</returns>
        public async Task<SmartContractModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un smart contract avec l'Id {id}");

            var scntr = await _unitOfWork.PFPmeSmartContractRepository.GetByIdAsync(id, _ => _.PFPmeActifs, _ => _.PFPmeContractStands);
            return _mapper.Map<SmartContractModel>(scntr);
        }

        /// <summary>
        /// "Obtenir un smart contract par actif
        /// </summary>
        /// <param name="idActif">idActif</param>
        /// <returns>SmartContract</returns>
        public async Task<SmartContractModel?> ObtenirParActif(int idActif)
        {
            _logger.LogInformation($"Obtenir un smart contract avec idActif {idActif}");

            var actif = await _unitOfWork.PFPmeActifRepository.GetByIdAsync(idActif);

            if (actif == null || !actif.IdeSmartContract.HasValue) { return null; }

            var smartContract = await _unitOfWork.PFPmeSmartContractRepository.GetByIdAsync(actif.IdeSmartContract.Value, _ => _.PFPmeActifs, _ => _.PFPmeContractStands);

            return _mapper.Map<SmartContractModel>(smartContract);
        }

        /// <summary>
        /// Obtenir la liste des smart contract par Pme
        /// </summary>
        /// <param name="idPme">idPme</param>
        /// <returns>Liste SmartContract</returns>
        public async Task<List<SmartContractModel>?> ObtenirParPme(int idPme)
        {
            _logger.LogInformation($"Obtenir la liste des smart contract avec idPme {idPme}");

            var actifs = await _unitOfWork.PFPmeActifRepository.ToListProjectedAsync(_ => _.IdePme == idPme && _.IdeSmartContract.HasValue, projection: _ => _.IdeSmartContract.Value);

            if (actifs == null || !actifs.Any()) { return null; }

            var smartContract = await _unitOfWork.PFPmeSmartContractRepository.ToListAsync(_ => actifs.Contains(_.Id), _ => _.PFPmeActifs, _ => _.PFPmeContractStands);
            return _mapper.Map<List<SmartContractModel>>(smartContract);
        }

        /// <summary>
        /// Obtenir la liste des smart contract
        /// </summary>
        /// <returns>Liste SmartContract</returns>
        public async Task<List<SmartContractModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des smart contract");

            var scntrs = await _unitOfWork.PFPmeSmartContractRepository.ToListAsync(_ => _.PFPmeContractStands);
            return _mapper.Map<List<SmartContractModel>>(scntrs);
        }
    }
}