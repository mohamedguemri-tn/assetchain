using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.ParametreBlockchain.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.ParametreBlockchain.Ajouter
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class ParmBlockchainService(
        ILogger<ParmBlockchainService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IParmBlockchainService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<ParmBlockchainService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Ajout du Parametre Blockchain
        /// </summary>
        /// <param name="model">ParmBlockchainModel</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(ParmBlockchainModel model)
        {
            _logger.LogInformation($"Ajout du Parametre Blockchain");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeParmtBlkChn>(model);
                _unitOfWork.PFPmeParmtBlkChnRepository.Creer(modelMap);
                result = await _unitOfWork.SaveChangesAsyncExceptionHandler();
            }
            catch (DataException e)
            {
                result = DbResult.ERROR;
                _logger.LogError(e, e.Message);
            }
            return result;
        }
    }
}