using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Actif.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.Actif.Ajouter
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
        /// Ajout d'un actif
        /// </summary>
        /// <param name="model">Actif</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(ActifModel model)
        {
            _logger.LogInformation($"Ajout d'un actif");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeActif>(model);
                _unitOfWork.PFPmeActifRepository.Creer(modelMap);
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