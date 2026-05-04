using AutoMapper;
using Microsoft.Extensions.Logging;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.FileStorage.Obtenir;
using PFPME.ServicesCore.Interfaces.Justificatif.Obtenir;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Services.Justificatif.Obtenir
{
        public class JustificatifService(
    ILogger<JustificatifService> logger,
    IUnitOfWork unitOfWork,
    IFileStorageService fileStorageService,
    IMapper mapper) : IJustificatifService
    {
        /// <summary>
        /// Interfaces
        /// </summary>
        private readonly ILogger<JustificatifService> _logger = logger;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IFileStorageService _fileStorageService = fileStorageService;

        public async Task<List<JustificatifModel>> ObtenirTous()
        {
            _logger.LogInformation($"Obtenir la liste de tout les justificatifs");

            var justificatifs = await _unitOfWork.PFPMEJustificatifRepository.ToListAsync();

            return _mapper.Map<List<JustificatifModel>>(justificatifs);
        }

        public async Task<JustificatifModel> Obtenir(int id)
        {
            _logger.LogInformation($"Obtenir un justificatif avec l'Id {id}");

            var justificatif = await _unitOfWork.PFPMEJustificatifRepository.GetByIdAsync(id);

            return _mapper.Map<JustificatifModel>(justificatif);
        }

        public async Task<List<JustificatifModel>> ObtenirParPme(int idPme)
        {
            _logger.LogInformation($"Obtenir la liste des justificatifs pour la pme {idPme}");

            var justificatifs = await _unitOfWork.PFPMEJustificatifRepository.ToListAsync(j => j.ProprietaireId == idPme);

            return _mapper.Map<List<JustificatifModel>>(justificatifs);
        }

        public async Task<List<JustificatifModel>> ObtenirParUtilisateur(string idUser)
        {
            _logger.LogInformation($"Obtenir la liste des justificatifs pour l'utilisateur {idUser}");

            var justificatifs = await _unitOfWork.PFPMEJustificatifRepository.ToListAsync(j => j.UserId == idUser);

            return _mapper.Map<List<JustificatifModel>>(justificatifs);
        }

        public async Task<(byte[]? fileBytes, string? fileName, string? contentType)> GetFileBytesAsync(int fileId)
        {
            var justificatif = await Obtenir(fileId);
            if (justificatif == null || string.IsNullOrWhiteSpace(justificatif.StoredFilePath))
                return (null, null, null);

            var (fileBytes, contentType) = await _fileStorageService.GetFileAsync(justificatif.StoredFilePath);
            if (fileBytes == null)
                return (null, null, null);

            // Prepare friendly file name (strip GUID)
            var originalName = Path.GetFileNameWithoutExtension(justificatif.StoredFilePath);
            var segments = originalName.Split('_');
            var friendlyName = (segments.Length > 1 ? string.Join("_", segments.Skip(1)) : originalName) + Path.GetExtension(justificatif.StoredFilePath);

            return (fileBytes, friendlyName, contentType);
        }
    }
}
