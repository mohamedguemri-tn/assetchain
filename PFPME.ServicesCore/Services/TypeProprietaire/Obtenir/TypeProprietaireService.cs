using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.TypeProprietaire.Obtenir;

namespace PFPME.ServicesCore.Services.TypeProprietaire.Obtenir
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
        /// Obtenir un type proprietaire avec le code
        /// </summary>
        /// <param name="code">Code</param>
        /// <returns>TypeProprietaire</returns>
        public async Task<TypeProprietaireModel> Obtenir(string code)
        {
            _logger.LogInformation($"Obtenir un type proprietaire avec le code {code}");

            var typeProprit = await _unitOfWork.PFPmeTypePropritRepository.FirstOrDefaultAsync(_ => _.CodProprit == code, _ => _.PFPmeProprits);
            return _mapper.Map<TypeProprietaireModel>(typeProprit);
        }

        /// <summary>
        /// Obtenir un type proprietaire avec l'Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>TypeProprietaire</returns>
        public async Task<TypeProprietaireModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un type proprietaire avec l'Id {id}");

            var typeProprit = await _unitOfWork.PFPmeTypePropritRepository.GetByIdAsync(id, _ => _.PFPmeProprits);
            return _mapper.Map<TypeProprietaireModel>(typeProprit);
        }

        /// <summary>
        /// Obtenir la liste des types proprietaire
        /// </summary>
        /// <returns>Liste TypeProprietaire</returns>
        public async Task<List<TypeProprietaireModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des types proprietaire");

            var typeProprits = await _unitOfWork.PFPmeTypePropritRepository.ToListAsync();
            return _mapper.Map<List<TypeProprietaireModel>>(typeProprits);
        }
    }
}