using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Statut.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.Statut.Supprimer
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
        /// Suppretion d'un statut
        /// </summary>
        /// <param name="model">Statut</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(StatutModel model)
        {
            _logger.LogInformation($"Suppretion d'un statut");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeParmtStat>(model);
                _unitOfWork.PFPmeParmtStatRepository.Supprimer(modelMap);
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
        /// Suppretion d'un statut avec code
        /// </summary>
        /// <param name="code">Code</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(string code)
        {
            _logger.LogInformation($"Suppretion d'un statut avec code {code}");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = await _unitOfWork.PFPmeParmtStatRepository.FirstOrDefaultAsync(_ => _.Id == code);
                _unitOfWork.PFPmeParmtStatRepository.Supprimer(modelMap);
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