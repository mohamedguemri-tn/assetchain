using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Actif.Obtenir;
using PFPME.ServicesCore.Interfaces.Proprietaire.Obtenir;
using System.Linq.Expressions;

namespace PFPME.ServicesCore.Services.Proprietaire.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    /// <param name="actifService">Interface Actif Service</param>
    public class ProprietaireService(
        ILogger<ProprietaireService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IActifService actifService) : IProprietaireService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<ProprietaireService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IActifService _actifService = actifService;



        public async Task<ProprietaireModel> ObtenirParNom(string nomAbreger)
        {
            _logger.LogInformation($"Obtenir un propriétaire par nom: {nomAbreger}");

            // Version optimale pour EF Core
            var nomRecherche = nomAbreger.ToUpper(); // Pré-calcul avant la requête

            Expression<Func<PFPmeProprit, bool>> expression = p =>
                p.NomAbreg.ToUpper() == nomRecherche ||
                p.NomContact.ToUpper() == nomRecherche;

            Expression<Func<PFPmeProprit, object>>[] includes =
            {
                p => p.IdeTypePropritNavigation,
                p => p.IdeSecteurActivtNavigation,
                p => p.CodStatNavigation
            };

            var prop = await _unitOfWork.PFPmePropritRepository
                .FirstOrDefaultAsync(expression, includes);

            if (prop == null)
            {
                throw new KeyNotFoundException($"Aucun propriétaire trouvé avec ce nom: {nomAbreger}");
            }

            return _mapper.Map<ProprietaireModel>(prop);
        }
        /// <summary>
        /// Obtenir un proprietaire avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Proprietaire</returns>
        ///
        public async Task<ProprietaireModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un actif avec l'Id {id}");

            var prop = await _unitOfWork.PFPmePropritRepository.GetByIdAsync(id,
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<ProprietaireModel>(prop);
        }

        /// <summary>
        /// Obtenir un Pme avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>PME</returns>
        public async Task<ProprietairePmeModel> ObtenirPme(int id)
        {
            _logger.LogInformation($"Obtenir un PME avec l'Id {id}");

            var prop = await _unitOfWork.PFPmePropritRepository.FirstOrDefaultAsync(
                _ => _.Id == id && _.IdeTypePropritNavigation.CodProprit == Constante.COD_PME,
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            var propModel = _mapper.Map<ProprietairePmeModel>(prop);
            propModel.Actifs = await _actifService.ObtenirParPme(propModel.Id);
            propModel.ActifsGarant = await _actifService.ObtenirParPmeAutreGarant(propModel.Id);

            return propModel;
        }

        public async Task<ProprietaireModel> ObtenirParNumFiscal(string numFiscal)
        {
            var prop = await _unitOfWork.PFPmePropritRepository.FirstOrDefaultAsync(p => p.NumFiscal == numFiscal);

            var propModel = _mapper.Map<ProprietairePmeModel>(prop);
            if (prop != null)
            {
                propModel.Actifs = await _actifService.ObtenirParPme(propModel.Id);
                propModel.ActifsGarant = await _actifService.ObtenirParPmeAutreGarant(propModel.Id);
            }
            return propModel;
        }



        /// <summary>
        /// Obtenir un gagant avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Garant</returns>
        public async Task<ProprietaireGarantModel> ObtenirGarant(int id)
        {
            _logger.LogInformation($"Obtenir un actif avec l'Id {id}");

            var prop = await _unitOfWork.PFPmePropritRepository.FirstOrDefaultAsync(
                _ => _.Id == id && _.IdeTypePropritNavigation.CodProprit == Constante.COD_GARNT,
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            var propModel = _mapper.Map<ProprietaireGarantModel>(prop);
            propModel.Actifs = await _actifService.ObtenirTousParGarant(propModel.Id);

            return propModel;
        }

        /// <summary>
        /// Obtenir un investisseur avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>Investisseur</returns>
        public async Task<ProprietaireInvestisseurModel> ObtenirInvestisseur(int id)
        {
            _logger.LogInformation($"Obtenir un investisseur avec l'Id {id}");

            var prop = await _unitOfWork.PFPmePropritRepository.FirstOrDefaultAsync(
                _ => _.Id == id && Constante.COD_INVS.Contains(_.IdeTypePropritNavigation.CodProprit),
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<ProprietaireInvestisseurModel>(prop);
        }

        /// <summary>
        /// Obtenir la liste des Garants
        /// </summary>
        /// <returns>Garants</returns>
        public async Task<List<ProprietaireGarantModel>> ObtenirGarants()
        {
            _logger.LogInformation($"Obtenir la liste des Garants");

            var objs = await _unitOfWork.PFPmePropritRepository.ToListAsync(
                _ => _.IdeTypePropritNavigation.CodProprit == Constante.COD_GARNT,
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<List<ProprietaireGarantModel>>(objs);
        }

        /// <summary>
        /// Obtenir la liste des Investisseurs
        /// </summary>
        /// <returns>Investisseurs</returns>
        public async Task<List<ProprietaireInvestisseurModel>> ObtenirInvestisseurs()
        {
            _logger.LogInformation($"Obtenir la liste des Investisseurs");

            var objs = await _unitOfWork.PFPmePropritRepository.ToListAsync(
                _ => Constante.COD_INVS.Contains(_.IdeTypePropritNavigation.CodProprit),
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<List<ProprietaireInvestisseurModel>>(objs);
        }

        /// <summary>
        /// Obtenir la liste des Pmes
        /// </summary>
        /// <returns>PMEs</returns>
        public async Task<List<ProprietairePmeModel>> ObtenirPmes()
        {
            _logger.LogInformation($"Obtenir la liste des Pmes");

            var objs = await _unitOfWork.PFPmePropritRepository.ToListAsync(
                _ => _.IdeTypePropritNavigation.CodProprit == Constante.COD_PME,
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<List<ProprietairePmeModel>>(objs);
        }

        /// <summary>
        /// Obtenir la liste des proprietaires
        /// </summary>
        /// <returns>Proprietaires</returns>
        public async Task<List<ProprietaireModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des proprietaires");

            var objs = await _unitOfWork.PFPmePropritRepository.ToListAsync(
                _ => _.IdeTypePropritNavigation,
                _ => _.IdeSecteurActivtNavigation,
                _ => _.CodStatNavigation);

            return _mapper.Map<List<ProprietaireModel>>(objs);
        }
    }
}