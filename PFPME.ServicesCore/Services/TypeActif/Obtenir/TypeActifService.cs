using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.TypeActif.Obtenir;

namespace PFPME.ServicesCore.Services.TypeActif.Obtenir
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
        /// Obtenir un type d'actif avec le code
        /// </summary>
        /// <param name="code">Code</param>
        /// <returns>TypeActif</returns>
        public async Task<TypeActifModel> Obtenir(string code)
        {
            _logger.LogInformation($"Obtenir un type d'actif avec le code {code}");

            var typeActif = await _unitOfWork.PFPmeTypeActifRepository.FirstOrDefaultAsync(_ => _.CodType == code, _ => _.ObjTypeNavigation);
            return _mapper.Map<TypeActifModel>(typeActif);
        }

        /// <summary>
        /// Obtenir un type d'actif avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>TypeActif</returns>
        public async Task<TypeActifModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un type d'actif avec l'Id {id}");

            var typeActif = await _unitOfWork.PFPmeTypeActifRepository.GetByIdAsync(id, _ => _.ObjTypeNavigation);
            return _mapper.Map<TypeActifModel>(typeActif);
        }

        /// <summary>
        /// Obtenir la liste des types d'actif avec l'Objet
        /// </summary>
        /// <param name="objet">Objet</param>
        /// <returns>Liste TypeActif</returns>
        public async Task<List<TypeActifModel>> ObtenirParObjet(string objet)
        {
            _logger.LogInformation($"Obtenir la liste des types d'actif avec l'Objet {objet}");

            var typeActifs = await _unitOfWork.PFPmeTypeActifRepository.ToListAsync(_ => _.ObjTypeNavigation);
            return _mapper.Map<List<TypeActifModel>>(typeActifs);
        }

        /// <summary>
        /// Obtenir la liste des types d'actif
        /// </summary>
        /// <returns>Liste TypeActif</returns>
        public async Task<List<TypeActifModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des types d'actif");

            var typeActifs = await _unitOfWork.PFPmeTypeActifRepository.ToListAsync(_ => _.ObjTypeNavigation);
            return _mapper.Map<List<TypeActifModel>>(typeActifs);
        }
    }
}