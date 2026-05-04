using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.ParametreBlockchain.Obtenir;

namespace PFPME.ServicesCore.Services.ParametreBlockchain.Obtenir
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class ParmBlockchainService(
        ILogger<ParmBlockchainService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IParmBlockchainService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<ParmBlockchainService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Obtenir Parametre Blockchain avec le clé
        /// </summary>
        /// <param name="key">Clé</param>
        /// <returns>ParmBlockchainModel</returns>
        public async Task<ParmBlockchainModel> Obtenir(string key)
        {
            _logger.LogInformation($"Obtenir Parametre Blockchain avec le code {key}");

            var parmtBlkChn = await _unitOfWork.PFPmeParmtBlkChnRepository.FirstOrDefaultAsync(_ => _.ParamKey == key);
            return _mapper.Map<ParmBlockchainModel>(parmtBlkChn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ParmBlockchainModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir Parametre Blockchain avec l'Id' {id}");

            var parmtBlkChn = await _unitOfWork.PFPmeParmtBlkChnRepository.GetByIdAsync(id);
            return _mapper.Map<ParmBlockchainModel>(parmtBlkChn);
        }

        /// <summary>
        /// Obtenir la liste des Parametre Blockchain avec l'Objet
        /// </summary>
        /// <param name="objet">Objet de groupement</param>
        /// <returns>Liste des Parametre Blockchain</returns>
        public async Task<List<ParmBlockchainModel>> ObtenirParObjet(string objet)
        {
            _logger.LogInformation($"Obtenir la liste des Parametre Blockchain avec l'Objet {objet}");

            var parmtBlkChns = await _unitOfWork.PFPmeParmtBlkChnRepository.ToListAsync();
            return _mapper.Map<List<ParmBlockchainModel>>(parmtBlkChns);
        }

        /// <summary>
        /// Obtenir la liste des Parametre Blockchain
        /// </summary>
        /// <returns>Liste des Parametre Blockchain</returns>
        public async Task<List<ParmBlockchainModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste des Parametre Blockchain");

            var parmtBlkChns = await _unitOfWork.PFPmeParmtBlkChnRepository.ToListAsync();
            return _mapper.Map<List<ParmBlockchainModel>>(parmtBlkChns);
        }
    }
}