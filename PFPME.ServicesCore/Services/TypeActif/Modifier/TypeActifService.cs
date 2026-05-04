using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.TypeActif.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.TypeActif.Modifier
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
        /// Modification d'un type d'actif 
        /// </summary>
        /// <param name="model">TypeActif</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(TypeActifModel model)
        {
            _logger.LogInformation($"Modification d'un type d'actif");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeTypeActif>(model);
                _unitOfWork.PFPmeTypeActifRepository.Modifier(modelMap);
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