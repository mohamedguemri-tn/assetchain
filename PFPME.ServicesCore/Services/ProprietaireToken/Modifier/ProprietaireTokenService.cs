using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.ProprietaireToken.Modifier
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
        /// Modification d'un proprietaire de Token
        /// </summary>
        /// <param name="model">ProprietaireToken</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(ProprietaireTokenModel model)
        {
            _logger.LogInformation($"Modification d'un proprietaire de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmePropritToken>(model);
                _unitOfWork.PFPmePropritTokenRepository.Modifier(modelMap);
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
        /// Modification des proprietaires de Token
        /// </summary>
        /// <param name="models">ProprietaireTokens</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(List<ProprietaireTokenModel> models)
        {
            _logger.LogInformation($"Modification des proprietaires de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelsMap = _mapper.Map<List<PFPmePropritToken>>(models);
                _unitOfWork.PFPmePropritTokenRepository.ModifierListe(modelsMap);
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