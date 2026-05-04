using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.FractionToken.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.FractionToken.Ajouter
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
        /// Ajout d'un fraction de Token
        /// </summary>
        /// <param name="model">fraction de Token</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(FractionTokenModel model)
        {
            _logger.LogInformation($"Ajout d'un fraction de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeFractnToken>(model);
                _unitOfWork.PFPmeFractnTokenRepository.Creer(modelMap);
                // Ajouter Fractionnement ici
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
        /// Ajout d'une liste des fractions de Token
        /// </summary>
        /// <param name="models">Liste fractions de Token</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(List<FractionTokenModel> models)
        {
            _logger.LogInformation($"Ajout d'une liste des fractions de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelsMap = _mapper.Map<List<PFPmeFractnToken>>(models);
                _unitOfWork.PFPmeFractnTokenRepository.CreerListe(modelsMap);
                // Ajouter Fractionnement ici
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