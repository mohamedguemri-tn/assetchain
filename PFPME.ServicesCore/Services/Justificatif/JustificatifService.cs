using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PFPME.Persistence.Entities;
using PFPME.Persistence.Interfaces;
using PFPME.ServicesCore.Interfaces.Justificatif.Ajouter;
using Microsoft.AspNetCore.Hosting;
using PFPME.ServicesCore.Interfaces.FileStorage.Ajouter;

public class JustificatifService(
    ILogger<JustificatifService> logger,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IFileStorageService fileStorageService,
    IHostingEnvironment env) : IJustificatifService
{
    private readonly ILogger<JustificatifService> _logger = logger;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;
    private readonly IHostingEnvironment _env = env;
    private readonly IFileStorageService _fileStorageService = fileStorageService;

    private string JustificatifUploadPath =>
     Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", "PFPME.ApplicationCoreAM", "wwwroot", "uploads", "justificatifs"));
    /*
    public async Task<List<PFPMEJustificatif>> UploadJustificatifsAsync(
        List<IFormFile> files,
        string userId,
        int? proprietaireId = null,
        Dictionary<string, string>? documentTypes = null)
    {
        var justificatifs = new List<PFPMEJustificatif>();

        if (!Directory.Exists(JustificatifUploadPath))
            Directory.CreateDirectory(JustificatifUploadPath);


        foreach (var file in files)
        {
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(JustificatifUploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var justificatif = new PFPMEJustificatif
            {
                FileName = file.FileName,
                StoredFilePath = Path.Combine("uploads", "justificatifs", fileName).Replace("\\", "/"),
                UserId = userId,
                ProprietaireId = proprietaireId ?? 0,
                DocumentType = documentTypes != null && documentTypes.TryGetValue(file.FileName, out var type)
                    ? type
                    : "Autre",
                DahCretn = DateTime.UtcNow,
                UtilsCretn = userId
            };

            justificatifs.Add(justificatif);
            _unitOfWork.PFPMEJustificatifRepository.Creer(justificatif);
        }

        await _unitOfWork.SaveChangesAsyncExceptionHandler();
        return justificatifs;
    }*/

    public async Task<List<PFPMEJustificatif>> UploadJustificatifsAsync(
        List<IFormFile> files,
        string userId,
        int? proprietaireId = null,
        Dictionary<string, string>? documentTypes = null)
    {
        var justificatifs = new List<PFPMEJustificatif>();

        for (int i = 0; i < files.Count; i++)
        {
            var file = files[i];
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

            using var stream = file.OpenReadStream();
            var storedRelativePath = await _fileStorageService.UploadFileAsync(stream, fileName, file.ContentType);

            var justificatif = new PFPMEJustificatif
            {
                FileName = file.FileName,
                StoredFilePath = storedRelativePath.Replace("\\", "/"),
                UserId = userId,
                ProprietaireId = proprietaireId,
                DocumentType = documentTypes != null && documentTypes.TryGetValue(i.ToString(), out var type)
                    ? type
                    : "Autre",
                DahCretn = DateTime.UtcNow,
                UtilsCretn = userId
            };

            justificatifs.Add(justificatif);
            _unitOfWork.PFPMEJustificatifRepository.Creer(justificatif);
        }

        await _unitOfWork.SaveChangesAsyncExceptionHandler();
        return justificatifs;
    }
}
