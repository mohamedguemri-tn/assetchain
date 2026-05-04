using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.StandardToken.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.StandardToken.Ajouter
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
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<DbResult> Ajouter(StandardTokenModel model)
        {
            _logger.LogInformation($"Ajout d'un Standard de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeContractStand>(model);
                _unitOfWork.PFPmeContractStandRepository.Creer(modelMap);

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
        /// 
        /// </summary>
        /// <param name="models"></param>
        /// <returns></returns>
        public async Task<DbResult> Ajouter(List<StandardTokenModel> models)
        {
            _logger.LogInformation($"Ajout d'une liste des Standards de Token");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelsMap = _mapper.Map<List<PFPmeContractStand>>(models);
                _unitOfWork.PFPmeContractStandRepository.CreerListe(modelsMap);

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