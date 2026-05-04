using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Actif.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.Actif.Modifier
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class ActifService(
        ILogger<ActifService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IActifService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<ActifService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Modification d'un actif 
        /// </summary>
        /// <param name="model">Actif</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(ActifModel model)
        {
            _logger.LogInformation($"Modification d'un actif");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeActif>(model);
                _unitOfWork.PFPmeActifRepository.Modifier(modelMap);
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
        /// Modification liste actifs
        /// </summary>
        /// <param name="models">Actifs</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(List<ActifModel> models)
        {
            _logger.LogInformation($"Modification liste actifs");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelsMap = _mapper.Map<List<PFPmeActif>>(models);
                _unitOfWork.PFPmeActifRepository.ModifierListe(modelsMap);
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