using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.ParametreBlockchain.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.ParametreBlockchain.Supprimer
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
        /// Suppretion du Parametre Blockchain
        /// </summary>
        /// <param name="model">Parametre Blockchain</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(ParmBlockchainModel model)
        {
            _logger.LogInformation($"Suppretion du Parametre Blockchain");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeParmtBlkChn>(model);
                _unitOfWork.PFPmeParmtBlkChnRepository.Supprimer(modelMap);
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
        /// Suppretion du Parametre Blockchain avec le clé
        /// </summary>
        /// <param name="kye">Clé</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(string key)
        {
            _logger.LogInformation($"Suppretion du Parametre Blockchain avec clé {key}");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = await _unitOfWork.PFPmeParmtBlkChnRepository.FirstOrDefaultAsync(_ => _.ParamKey == key);
                _unitOfWork.PFPmeParmtBlkChnRepository.Supprimer(modelMap);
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
        /// Suppretion du Parametre Blockchain avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion du Parametre Blockchain avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = await _unitOfWork.PFPmeParmtBlkChnRepository.GetByIdAsync(id);
                _unitOfWork.PFPmeParmtBlkChnRepository.Supprimer(modelMap);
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