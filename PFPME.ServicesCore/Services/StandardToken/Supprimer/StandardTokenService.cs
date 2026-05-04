using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.StandardToken.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.StandardToken.Supprimer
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
        /// Suppretion d'un standard de Token
        /// </summary>
        /// <param name="model">StandardToken</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(StandardTokenModel model)
        {
            _logger.LogInformation($"Suppretion d'un standard de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeContractStand>(model);
                _unitOfWork.PFPmeContractStandRepository.Supprimer(modelMap);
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
        /// Suppretion d'un standard de Token par Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion d'un standard de Token avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var obj = await _unitOfWork.PFPmeContractStandRepository.GetByIdAsync(id);
                _unitOfWork.PFPmeContractStandRepository.Supprimer(obj);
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
        /// Suppretion des standards de Token par contat
        /// </summary>
        /// <param name="idContrat">idContrat</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> SupprimerParContrat(int idContrat)
        {
            _logger.LogInformation($"Suppretion des standards de Token avec le contat {idContrat}");
            DbResult result = DbResult.ERROR;
            try
            {
                var objs = await _unitOfWork.PFPmeContractStandRepository.ToListAsync(_ => _.IdeSmartContract == idContrat);
                _unitOfWork.PFPmeContractStandRepository.SupprimerListe(objs);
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