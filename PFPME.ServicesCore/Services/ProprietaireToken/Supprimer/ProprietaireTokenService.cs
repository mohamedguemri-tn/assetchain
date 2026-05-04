using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.ProprietaireToken.Supprimer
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
        /// Suppretion d'un proprietaire de Token
        /// </summary>
        /// <param name="model">ProprietaireToken</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(ProprietaireTokenModel model)
        {
            _logger.LogInformation($"Suppretion d'un proprietaire de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmePropritToken>(model);
                _unitOfWork.PFPmePropritTokenRepository.Supprimer(modelMap);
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
        /// Suppretion d'un proprietaire de Token par Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion d'un proprietaire de Token avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var obj = await _unitOfWork.PFPmePropritTokenRepository.GetByIdAsync(id);
                _unitOfWork.PFPmePropritTokenRepository.Supprimer(obj);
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
        /// Suppretion des proprietaires de Token par un Id Fraction
        /// </summary>
        /// <param name="idFraction">Id Fraction</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> SupprimerParFraction(int idFraction)
        {
            _logger.LogInformation($"Suppretion des proprietaires de Token avec une fraction {idFraction}");
            DbResult result = DbResult.ERROR;
            try
            {
                var objs = await _unitOfWork.PFPmePropritTokenRepository.ToListAsync(_ => _.IdeFractnToken == idFraction);
                _unitOfWork.PFPmePropritTokenRepository.SupprimerListe(objs);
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
        /// Suppretion des proprietaires de Token par un Id Token
        /// </summary>
        /// <param name="idToken">Id Token</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> SupprimerParToken(int idToken)
        {
            _logger.LogInformation($"Suppretion des proprietaires de Token avec un Token {idToken}");
            DbResult result = DbResult.ERROR;
            try
            {
                var objs = await _unitOfWork.PFPmePropritTokenRepository.ToListAsync(_ => _.IdeToken == idToken);
                _unitOfWork.PFPmePropritTokenRepository.SupprimerListe(objs);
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