using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.SecteurActivite.Ajouter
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
        /// Ajout du secteur d'activite
        /// </summary>
        /// <param name="model">SecteurActivite</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(SecteurActiviteModel model)
        {
            _logger.LogInformation($"Ajout du secteur d'activite");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeSecteurActivt>(model);
                _unitOfWork.PFPmeSecteurActivtRepository.Creer(modelMap);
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