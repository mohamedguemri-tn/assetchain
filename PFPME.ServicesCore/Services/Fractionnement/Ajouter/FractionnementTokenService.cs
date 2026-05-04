using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Fractionnement.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.Fractionnement.Ajouter
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class FractionnementTokenService(
        ILogger<FractionnementTokenService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IFractionnementTokenService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<FractionnementTokenService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Ajout d'un fractionnement d'un Token
        /// </summary>
        /// <param name="model">Fractionnement</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(FractionnementTokenModel model)
        {
            _logger.LogInformation($"Ajout d'un actif");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeFractnmntToken>(model);
                _unitOfWork.PFPmeFractnmntTokenRepository.Creer(modelMap);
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