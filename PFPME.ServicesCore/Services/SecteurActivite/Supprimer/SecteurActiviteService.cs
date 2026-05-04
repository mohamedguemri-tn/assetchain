using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.SecteurActivite.Supprimer
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class SecteurActiviteService(
        ILogger<SecteurActiviteModel> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ISecteurActiviteService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<SecteurActiviteModel> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Suppretion du secteur d'activite
        /// </summary>
        /// <param name="model">SecteurActivite</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(SecteurActiviteModel model)
        {
            _logger.LogInformation($"Suppretion du secteur d'activite");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeSecteurActivt>(model);
                _unitOfWork.PFPmeSecteurActivtRepository.Supprimer(modelMap);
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
        /// Suppretion du secteur d'activite
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion du secteur d'activite avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var obj = await _unitOfWork.PFPmeSecteurActivtRepository.GetByIdAsync(id);
                _unitOfWork.PFPmeSecteurActivtRepository.Supprimer(obj);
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