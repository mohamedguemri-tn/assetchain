using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.TypeProprietaire.Modifier;
using System.Data;

namespace PFPME.ServicesCore.Services.TypeProprietaire.Modifier
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class TypeProprietaireService(
        ILogger<TypeProprietaireService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ITypeProprietaireService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<TypeProprietaireService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Modification d'un type proprietaire
        /// </summary>
        /// <param name="model">TypeProprietaire</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Modifier(TypeProprietaireModel model)
        {
            _logger.LogInformation($"Modification d'un type proprietaire");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeTypeProprit>(model);
                _unitOfWork.PFPmeTypePropritRepository.Modifier(modelMap);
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