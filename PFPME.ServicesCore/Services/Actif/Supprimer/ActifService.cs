using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Actif.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.Actif.Supprimer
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
        /// Suppretion d'un actif
        /// </summary>
        /// <param name="model">Actif</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(ActifModel model)
        {
            _logger.LogInformation($"Suppretion d'un actif");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeActif>(model);
                _unitOfWork.PFPmeActifRepository.Supprimer(modelMap);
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
        /// Suppretion d'un actif
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion d'un actif avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var obj = await _unitOfWork.PFPmeActifRepository.GetByIdAsync(id);
                _unitOfWork.PFPmeActifRepository.Supprimer(obj);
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
        /// Suppretion des actifs d'un garant
        /// </summary>
        /// <param name="idGarant">Id Garant</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> SupprimerParGarant(int idGarant)
        {
            _logger.LogInformation($"Suppretion des actifs avec un garant {idGarant}");
            DbResult result = DbResult.ERROR;
            try
            {
                var objs = await _unitOfWork.PFPmeActifRepository.ToListAsync(_ => _.IdeGarnt == idGarant);
                _unitOfWork.PFPmeActifRepository.SupprimerListe(objs);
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
        /// Suppretion des actifs d'un pme
        /// </summary>
        /// <param name="idPme">Id Pme</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> SupprimerParPme(int idPme)
        {
            _logger.LogInformation($"Suppretion des actifs avec un pme {idPme}");
            DbResult result = DbResult.ERROR;
            try
            {
                var objs = await _unitOfWork.PFPmeActifRepository.ToListAsync(_ => _.IdePme == idPme);
                _unitOfWork.PFPmeActifRepository.SupprimerListe(objs);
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