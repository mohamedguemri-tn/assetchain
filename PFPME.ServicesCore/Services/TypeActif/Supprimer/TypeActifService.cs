using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.TypeActif.Supprimer;
using System.Data;

namespace PFPME.ServicesCore.Services.TypeActif.Supprimer
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class TypeActifService(
        ILogger<TypeActifService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ITypeActifService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<TypeActifService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Suppretion d'un type d'actif
        /// </summary>
        /// <param name="model">TypeActif</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(TypeActifModel model)
        {
            _logger.LogInformation($"Suppretion d'un type d'actif'");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeTypeActif>(model);
                _unitOfWork.PFPmeTypeActifRepository.Supprimer(modelMap);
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
        /// Suppretion d'un type d'actif avec code
        /// </summary>
        /// <param name="code">Code</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(string code)
        {
            _logger.LogInformation($"Suppretion d'un type d'actif avec code {code}");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = await _unitOfWork.PFPmeTypeActifRepository.FirstOrDefaultAsync(_ => _.CodType == code);
                _unitOfWork.PFPmeTypeActifRepository.Supprimer(modelMap);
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
        /// Suppretion d'un type d'actif avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Supprimer(int id)
        {
            _logger.LogInformation($"Suppretion d'un type d'actif avec l'Id {id}");
            DbResult result = DbResult.ERROR;
            try
            {
                var obj = await _unitOfWork.PFPmeTypeActifRepository.GetByIdAsync(id);
                _unitOfWork.PFPmeTypeActifRepository.Supprimer(obj);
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