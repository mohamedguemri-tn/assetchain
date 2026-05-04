using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Proprietaire.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.Proprietaire.Modifier
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class ProprietaireService(
        ILogger<ProprietaireService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IProprietaireService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<ProprietaireService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Modification d'un proprietaire 
        /// </summary>
        /// <param name="model">Proprietaire</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(ProprietaireModel model)
        {
            _logger.LogInformation($"Modification d'un proprietaire");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeProprit>(model);
                _unitOfWork.PFPmePropritRepository.Modifier(modelMap);
                result = await _unitOfWork.SaveChangesAsyncExceptionHandler();
            }
            catch (DataException e)
            {
                result = DbResult.ERROR;
                _logger.LogError(e, e.Message);
            }
            return result;
        }

        public async Task<DbResult> ModifierObtenir(PFPME.Models.Obtenir.ProprietaireModel model)
        {
            _logger.LogInformation($"Modification d'un proprietaire");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeProprit>(model);
                _unitOfWork.PFPmePropritRepository.Modifier(modelMap);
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