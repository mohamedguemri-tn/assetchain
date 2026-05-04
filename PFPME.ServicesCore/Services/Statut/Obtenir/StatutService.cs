using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Statut.Obtenir;

namespace PFPME.ServicesCore.Services.Statut.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class StatutService(
        ILogger<StatutService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IStatutService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<StatutService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir statut avec code
        /// </summary>
        /// <param name="code">Code</param>
        /// <returns>Statut</returns>
        public async Task<StatutModel> Obtenir(string code)
        {
            _logger.LogInformation($"Obtenir statut avec le code {code}");

            var stat = await _unitOfWork.PFPmeParmtStatRepository.FirstOrDefaultAsync(_ => _.Id == code);
            return _mapper.Map<StatutModel>(stat);
        }

        /// <summary>
        /// Obtenir la liste des statuts avec l'objet
        /// </summary>
        /// <param name="objet"></param>
        /// <returns>Liste des statuts</returns>
        public async Task<List<StatutModel>> ObtenirParObjet(string objet)
        {
            _logger.LogInformation($"Obtenir la liste des statuts avec l'Objet {objet}");

            var stats = await _unitOfWork.PFPmeParmtStatRepository.ToListOrderByAsync(_ => _.ObjStat == objet, _ => _.OrdreAffch);
            return _mapper.Map<List<StatutModel>>(stats);
        }

        /// <summary>
        /// Obtenir la liste des statuts
        /// </summary>
        /// <returns>Liste des statuts</returns>
        public async Task<List<StatutModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des statuts");

            var stats = await _unitOfWork.PFPmeParmtStatRepository.ToListOrderByAsync(_ => _.ObjStat);
            return _mapper.Map<List<StatutModel>>(stats);
        }
    }
}