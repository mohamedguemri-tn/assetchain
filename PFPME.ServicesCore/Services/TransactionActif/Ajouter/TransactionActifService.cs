using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.TransactionActif.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.TransactionActif.Ajouter
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class TransactionActifService(
        ILogger<TransactionActifService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ITransactionActifService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<TransactionActifService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public async Task<DbResult> Ajouter(TransactionActifModel model)
        {
            _logger.LogInformation($"Ajout d'une transaction d'actif");
            DbResult result = DbResult.ERROR;
            try
            {
                var modelMap = _mapper.Map<PFPmeTransActif>(model);
                _unitOfWork.PFPmeTransActifRepository.Creer(modelMap);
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