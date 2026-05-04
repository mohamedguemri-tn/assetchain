using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Actif.Obtenir;

namespace PFPME.ServicesCore.Services.Actif.Obtenir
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
        /// Obtenir un actif avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Actif</returns>
        public async Task<ActifModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un actif avec l'Id {id}");

            var actif = await _unitOfWork.PFPmeActifRepository.GetByIdAsync(id,
                _ => _.IdePmeNavigation,
                _ => _.IdeGarntNavigation,
                _ => _.IdeTypeActifNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeSmartContractNavigation);

            return _mapper.Map<ActifModel>(actif);
        }

        /// <summary>
        /// Obtenir la liste des actifs par un pme
        /// </summary>
        /// <param name="idPme">Id Pme</param>
        /// <returns>Liste Actif</returns>
        public async Task<List<ActifModel>> ObtenirParPme(int idPme)
        {
            _logger.LogInformation($"Obtenir la liste des actifs par le pme {idPme}");

            var actifs = await _unitOfWork.PFPmeActifRepository.ToListAsync(_ => _.IdePme == idPme && _.IdeGarnt == idPme,
                _ => _.IdePmeNavigation,
                _ => _.IdeGarntNavigation,
                _ => _.IdeTypeActifNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeSmartContractNavigation);

            return _mapper.Map<List<ActifModel>>(actifs);
        }

        /// <summary>
        /// Obtenir la liste des actifs des autres garnats par un pme 
        /// </summary>
        /// <param name="idPme">Id Pme</param>
        /// <returns>Liste Actif</returns>
        public async Task<List<ActifModel>> ObtenirParPmeAutreGarant(int idPme)
        {
            _logger.LogInformation($"Obtenir la liste des actifs des autres garnats par un pme  {idPme}");

            var actifs = await _unitOfWork.PFPmeActifRepository.ToListAsync(_ => _.IdePme == idPme && _.IdeGarnt != idPme,
                _ => _.IdePmeNavigation,
                _ => _.IdeGarntNavigation,
                _ => _.IdeTypeActifNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeSmartContractNavigation);

            return _mapper.Map<List<ActifModel>>(actifs);
        }

        /// <summary>
        /// Obtenir la liste des actifs par un garant
        /// </summary>
        /// <param name="idGarant">Id Garant</param>
        /// <returns>Liste Actif</returns>
        public async Task<List<ActifModel>> ObtenirTousParGarant(int idGarant)
        {
            _logger.LogInformation($"Obtenir la liste des actifs par le garant {idGarant}");

            var actifs = await _unitOfWork.PFPmeActifRepository.ToListAsync(_ => _.IdeGarnt == idGarant,
                _ => _.IdePmeNavigation,
                _ => _.IdeGarntNavigation,
                _ => _.IdeTypeActifNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeSmartContractNavigation);

            return _mapper.Map<List<ActifModel>>(actifs);
        }

        /// <summary>
        /// Obtenir la liste des actifs par un pme
        /// </summary>
        /// <param name="idPme">Id Pme</param>
        /// <returns>Liste Actif</returns>
        public async Task<List<ActifModel>> ObtenirTousParPme(int idPme)
        {
            _logger.LogInformation($"Obtenir la liste des actifs par le pme {idPme}");

            var actifs = await _unitOfWork.PFPmeActifRepository.ToListAsync(_ => _.IdePme == idPme,
                _ => _.IdePmeNavigation,
                _ => _.IdeGarntNavigation,
                _ => _.IdeTypeActifNavigation,
                _ => _.CodStatNavigation,
                _ => _.IdeSmartContractNavigation);

            return _mapper.Map<List<ActifModel>>(actifs);
        }

        /// <summary>
        /// Obtenir la liste des actifs
        /// </summary>
        /// <returns>Liste Actif</returns>
        public async Task<List<ActifModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des actifs");

            var actifs = await _unitOfWork.PFPmeActifRepository.ToListAsync();

            return _mapper.Map<List<ActifModel>>(actifs);
        }
    }
}