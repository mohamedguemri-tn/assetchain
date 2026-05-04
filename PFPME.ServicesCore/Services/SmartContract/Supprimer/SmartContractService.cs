using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.SmartContract.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.SmartContract.Supprimer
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
        /// Suppretion d'un smart contract
        /// </summary>
        /// <param name="model">SmartContract</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(SmartContractModel model)
        {
            _logger.LogInformation($"Suppretion d'un smart contract");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeSmartContract>(model);
                _unitOfWork.PFPmeSmartContractRepository.Supprimer(modelMap);
                result = await _unitOfWork.SaveChangesAsyncExceptionHandler();
            }
            catch (DataException e)
            {
                result = DbResult.ERROR;
                _logger.LogError(e, e.Message);
            }
            return result;
        }

        /// <summary>
        /// Suppretion d'un smart contract par Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion d'un smart contract avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var obj = await _unitOfWork.PFPmeSmartContractRepository.GetByIdAsync(id);
                _unitOfWork.PFPmeSmartContractRepository.Supprimer(obj);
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