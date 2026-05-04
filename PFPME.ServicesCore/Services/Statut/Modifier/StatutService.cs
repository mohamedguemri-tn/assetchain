using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Statut.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.Statut.Modifier
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class StatutService(
        ILogger<StatutService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IStatutService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<StatutService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Modification d'un statut
        /// </summary>
        /// <param name="model">Statut</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(StatutModel model)
        {
            _logger.LogInformation($"Modification d'un statut");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeParmtStat>(model);
                _unitOfWork.PFPmeParmtStatRepository.Modifier(modelMap);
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