using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.ProprietaireToken.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.ProprietaireToken.Ajouter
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
        /// Ajout d'un proprietaire de Token
        /// </summary>
        /// <param name="model">ProprietaireToken</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(ProprietaireTokenModel model)
        {
            _logger.LogInformation($"Ajout d'un proprietaire de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmePropritToken>(model);
                _unitOfWork.PFPmePropritTokenRepository.Creer(modelMap);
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
        /// Ajout des proprietaires de Token
        /// </summary>
        /// <param name="models">ProprietaireTokens</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(List<ProprietaireTokenModel> models)
        {
            _logger.LogInformation($"Ajout des proprietaires de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelsMap = _mapper.Map<List<PFPmePropritToken>>(models);
                _unitOfWork.PFPmePropritTokenRepository.CreerListe(modelsMap);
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