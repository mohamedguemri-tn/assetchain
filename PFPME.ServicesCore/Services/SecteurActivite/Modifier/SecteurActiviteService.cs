using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.SecteurActivite.Modifier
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
        /// Modification du secteur d'activite
        /// </summary>
        /// <param name="model">SecteurActivite</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(SecteurActiviteModel model)
        {
            _logger.LogInformation($"Modification du secteur d'activite");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeSecteurActivt>(model);
                _unitOfWork.PFPmeSecteurActivtRepository.Modifier(modelMap);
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