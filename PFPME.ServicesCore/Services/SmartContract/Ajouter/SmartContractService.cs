using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.SmartContract.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.SmartContract.Ajouter
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class SmartContractService(
        ILogger<SmartContractService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : ISmartContractService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<SmartContractService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        /// <summary>
        /// Ajout d'un smart contract
        /// </summary>
        /// <param name="model">SmartContract</param>
        /// <returns>DbResult</returns>
        public async Task<DbResult> Ajouter(SmartContractModel model)
        {
            _logger.LogInformation($"Ajout d'un smart contract");

            try
            {
                var modelMap = _mapper.Map<PFPmeSmartContract>(model);
                _unitOfWork.PFPmeSmartContractRepository.Creer(modelMap);
                return await _unitOfWork.SaveChangesAsyncExceptionHandler();
            }
            catch (DataException e)
            {
                _logger.LogError(e, e.Message);
                return DbResult.ERROR;
            }
        }

        /// <summary>
        /// Ajout d'un smart contract avec l'ajout des standard du contrat et l'association des actifs
        /// </summary>
        /// <param name="model">SmartContract</param>
        /// <returns>SaveDbResult</returns>
        public async Task<SaveDbResult> AjouterTous(SmartContractTousModel model)
        {
            _logger.LogInformation($"Ajout d'un smart contract avec l'ajout des standard du contrat et l'association des actifs");

            SaveDbResult saveDbResult = new()
            {
                DbResult = DbResult.ERROR
            };

            try
            {
                var modelStds = model.Standards;
                var modelActifs = model.Actifs;
                if (modelStds == null || modelActifs == null)
                {
                    saveDbResult.DataException = new DataException($"Le Contrat manque des informations : [{model.Standards.Count} Standards] [{model.Actifs.Count} Actifs]");
                    return saveDbResult;
                }

                var modelMap = _mapper.Map<PFPmeSmartContract>(model);
                _unitOfWork.PFPmeSmartContractRepository.Creer(modelMap);
                var scResult = await _unitOfWork.SaveChangesAsyncExceptionHandler();

                if (scResult == DbResult.SUCCES)
                {
                    foreach (var act in modelStds)
                    {
                        act.IdSmartContract = modelMap.Id;
                    }
                    var modelStdsMap = _mapper.Map<List<PFPmeContractStand>>(modelStds);
                    _unitOfWork.PFPmeContractStandRepository.CreerListe(modelStdsMap);

                    foreach (var act in modelActifs)
                    {
                        act.IdSmartContract = modelMap.Id;
                    }
                    var modelActifsMap = _mapper.Map<List<PFPmeActif>>(modelActifs);
                    _unitOfWork.PFPmeActifRepository.ModifierListe(modelActifsMap);

                    saveDbResult.DbResult = await _unitOfWork.SaveChangesAsyncExceptionHandler();
                }
                else
                {
                    saveDbResult.DbResult = scResult;
                    saveDbResult.DataException = new DataException($"Sauvegarde avec erreur");
                }
            }
            catch (DataException e)
            {
                saveDbResult.DataException = e;
                _logger.LogError(e, e.Message);
            }

            return saveDbResult;
        }
    }
}