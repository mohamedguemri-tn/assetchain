using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.SecteurActivite.Obtenir;

namespace PFPME.ServicesCore.Services.SecteurActivite.Obtenir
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
        /// Obtenir la liste des Secteurs Activite
        /// </summary>
        /// <param name="actif">Filtre</param>
        /// <returns>liste des Secteurs Activite filtré</returns>
        public async Task<List<SecteurActiviteModel>> Obtenir(bool actif)
        {
            _logger.LogInformation($"Obtenir la liste des secteurs d'activite");

            var secteurs = await _unitOfWork.PFPmeSecteurActivtRepository.ToListAsync(
                _ => actif ? _.CodStat == Constante.COD_STAT_TOUT_ACTIF : _.CodStat == Constante.COD_STAT_TOUT_INACTIF,
                _ => _.CodStatNavigation);
            return _mapper.Map<List<SecteurActiviteModel>>(secteurs);
        }

        /// <summary>
        /// Obtenir un Secteur Activite par id
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>Secteur Activite</returns>
        public async Task<SecteurActiviteModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir secteur d'activite avec l'Id {id}");

            var secteur = await _unitOfWork.PFPmeSecteurActivtRepository.GetByIdAsync(id, _ => _.CodStatNavigation, _ => _.PFPmeProprits);
            return _mapper.Map<SecteurActiviteModel>(secteur);
        }

        /// <summary>
        /// Obtenir un Secteur Activite par code
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<SecteurActiviteModel> Obtenir(string code)
        {
            _logger.LogInformation($"Obtenir secteur d'activite avec le code {code}");

            var secteur = await _unitOfWork.PFPmeSecteurActivtRepository.FirstOrDefaultAsync(_ => _.CodSecteur == code, _ => _.CodStatNavigation);
            return _mapper.Map<SecteurActiviteModel>(secteur);
        }

        /// <summary>
        /// Obtenir la liste des Secteurs Activite
        /// </summary>
        /// <returns>liste des Secteurs Activite</returns>
        public async Task<List<SecteurActiviteModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des secteurs d'activite");

            var secteurs = await _unitOfWork.PFPmeSecteurActivtRepository.ToListAsync(_ => _.CodStatNavigation);
            return _mapper.Map<List<SecteurActiviteModel>>(secteurs);
        }
    }
}