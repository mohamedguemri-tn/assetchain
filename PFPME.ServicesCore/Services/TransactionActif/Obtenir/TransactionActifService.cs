using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.TransactionActif.Obtenir;

namespace PFPME.ServicesCore.Services.TransactionActif.Obtenir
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

        public async Task<TransactionActifModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir une transaction d'actif avec l'Id {id}");

            var transActif = await _unitOfWork.PFPmeTransActifRepository.GetByIdAsync(id, _ => _.TypeTransNavigation, _ => _.IdePmeActifNavigation);
            return _mapper.Map<TransactionActifModel>(transActif);
        }

        public async Task<List<TransactionActifModel>> ObtenirParActif(int idActif)
        {
            _logger.LogInformation($"Obtenir la liste des transactions d'un actif");

            var transActifs = await _unitOfWork.PFPmeTransActifRepository.ToListAsync(_ => _.IdePmeActif == idActif, _ => _.TypeTransNavigation);
            return _mapper.Map<List<TransactionActifModel>>(transActifs);
        }

        public async Task<List<TransactionActifModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des transactions d'actif");

            var transActifs = await _unitOfWork.PFPmeTransActifRepository.ToListAsync(_ => _.TypeTransNavigation);
            return _mapper.Map<List<TransactionActifModel>>(transActifs);
        }
    }
}