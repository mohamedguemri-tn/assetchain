using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.StandardToken.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.StandardToken.Modifier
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
        /// Modification d'un Standard de Token
        /// </summary>
        /// <param name="model">StandardToken</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(StandardTokenModel model)
        {
            _logger.LogInformation($"Modification d'un Standard de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeContractStand>(model);
                _unitOfWork.PFPmeContractStandRepository.Modifier(modelMap);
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
        /// Modification d'une liste des Standards de Token
        /// </summary>
        /// <param name="models">Liste StandardToken</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(List<StandardTokenModel> models)
        {
            _logger.LogInformation($"Modification d'une liste des Standards de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelsMap = _mapper.Map<List<PFPmeContractStand>>(models);
                _unitOfWork.PFPmeContractStandRepository.ModifierListe(modelsMap);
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