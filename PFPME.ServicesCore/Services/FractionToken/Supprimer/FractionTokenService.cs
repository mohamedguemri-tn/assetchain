using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.FractionToken.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.FractionToken.Supprimer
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
        /// Suppretion d'un fraction de Token
        /// </summary>
        /// <param name="model">fraction de Token</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(FractionTokenModel model)
        {
            _logger.LogInformation($"Suppretion d'un fraction de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeFractnToken>(model);
                _unitOfWork.PFPmeFractnTokenRepository.Supprimer(modelMap);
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
        /// Suppretion d'un fraction de Token
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion d'un fraction de Token avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var obj = await _unitOfWork.PFPmeFractnTokenRepository.GetByIdAsync(id);
                _unitOfWork.PFPmeFractnTokenRepository.Supprimer(obj);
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
        /// Suppretion des fractions d'un Token
        /// </summary>
        /// <param name="idToken">Id Token</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> SupprimerParToken(int idToken)
        {
            _logger.LogInformation($"Suppretion des fraction de Token avec le Token {idToken}");
            DbResult result = DbResult.ERROR;
            try
            {
                var objs = await _unitOfWork.PFPmeFractnTokenRepository.ToListAsync(_ => _.IdeToken == idToken);
                _unitOfWork.PFPmeFractnTokenRepository.SupprimerListe(objs);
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