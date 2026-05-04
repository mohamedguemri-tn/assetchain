using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Helpers.Enums;
using PFPME.Models.Envoyer;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Proprietaire.Ajouter;
using System.Data;

namespace PFPME.ServicesCore.Services.Proprietaire.Ajouter
{
    /// <summary>
    /// Initialise une nouvelle instance
    /// </summary>
    /// <param name="logger">Interface Logger</param>
    /// <param name="unitOfWork">Interface Unit of Work</param>
    /// <param name="mapper">Interface Mapper</param>
    public class ProprietaireService(
        ILogger<ProprietaireService> logger,
        IUnitOfWork unitOfWork,
        IMapper mapper) : IProprietaireService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<ProprietaireService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public async Task<int?> ajouterMembreAsync(int pmeId, PFPmeUser user)
        {
            try
            {
                _logger.LogInformation($"Ajout d’un membre à la PME ID {pmeId}");

                var pme = await _unitOfWork.PFPmePropritRepository.FirstOrDefaultAsync(p => p.Id == pmeId);

                if (pme == null)
                {
                    _logger.LogWarning($"PME with ID {pmeId} not found");
                    return null;
                }

                // Avoid duplicates
                if (!pme.Users.Any(u => u.Id == user.Id))
                {
                    pme.Users.Add(user);
                }

                _unitOfWork.PFPmePropritRepository.Modifier(pme);  

                var result = await _unitOfWork.SaveChangesAsyncExceptionHandler();

                return result == DbResult.SUCCES ? pmeId : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'ajout du membre à la PME.");
                return null;
            }
        }



        /// <summary>
        /// Ajout d'un proprietaire
        /// </summary>
        /// <param name="model">proprietaire</param>
        /// <returns>DbResult</returns>
        public async Task<int?> Ajouter(ProprietaireModel model)
        {
            _logger.LogInformation($"Ajout d'un proprietaire");
            try
            {
                var modelMap = _mapper.Map<PFPmeProprit>(model);
                _unitOfWork.PFPmePropritRepository.Creer(modelMap);
                var result = await _unitOfWork.SaveChangesAsyncExceptionHandler();

                if (result == DbResult.SUCCES)
                {
                    return modelMap.Id; 
                }

                return null;
            }
            catch (DataException e)
            {
                _logger.LogError(e, e.Message);
                return null;
            }
        }

    }
}