using PFPME.ServicesCore.Interfaces.FileStorage.Obtenir;
using System.Net;
using System.Net.Http.Headers;
using O = PFPME.ServicesCore.Interfaces.Justificatif.Obtenir;


namespace PFPME.ApplicationCoreOB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JustificatifController(O.IJustificatifService sObtenir, IFileStorageService fileStorageService) : ControllerBase
    {
        private readonly string _fileStoragePath = "wwwroot\\uploads";

        private readonly O.IJustificatifService _sObtenir = sObtenir;
        private readonly IFileStorageService _fileStorageService = fileStorageService;

        [HttpGet(Helpers.ConstanteAPI.ObtenirTous)]
        public async Task<IActionResult> ObtenirTous()
        {
            var result = await _sObtenir.ObtenirTous();

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "/{id}")]
        public async Task<IActionResult> Obtenir(int id)
        {
            var result = await _sObtenir.Obtenir(id);
            if (result == null) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}", id);

            return Ok(result);
        }


        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-pme/{idpme}")]
        public async Task<IActionResult> ObtenirParPme(int idpme)
        {
            var result = await _sObtenir.ObtenirParPme(idpme);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-pme", idpme);

            return Ok(result);
        }

        [HttpGet(Helpers.ConstanteAPI.Obtenir + "-user/{UserId}")]
        public async Task<IActionResult> ObtenirParUser(string UserId)
        {
            var result = await _sObtenir.ObtenirParUtilisateur(UserId);
            if (result == null || result.Count == 0) return Result.NotFound($"{this.GetType().Name}.{Helpers.ConstanteAPI.Obtenir}-user", UserId);

            return Ok(result);
        }

        /* [HttpGet("download/{fileId}")]
         public async Task<IActionResult> DownloadFile(int fileId)
         {
             var justificatif = await _sObtenir.Obtenir(fileId);
             if (justificatif == null || string.IsNullOrWhiteSpace(justificatif.StoredFilePath))
             {
                 return NotFound("Justificatif introuvable ou chemin de fichier invalide.");
             }

             // Ensure no directory traversal is possible
             var safeRelativePath = justificatif.StoredFilePath.Replace("/", Path.DirectorySeparatorChar.ToString());
             var fullPath = Path.Combine("wwwroot", safeRelativePath);

             if (!System.IO.File.Exists(fullPath))
             {
                 return NotFound($"Fichier non trouvé: {fullPath}");
             }

             var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);

             // Extract user-friendly name (remove GUID prefix if applicable)
             var originalName = Path.GetFileNameWithoutExtension(justificatif.StoredFilePath);
             var segments = originalName.Split('_');
             var friendlyName = (segments.Length > 1 ? string.Join("_", segments.Skip(1)) : originalName) + ".pdf";

             return File(fileBytes, "application/pdf", friendlyName);
         }


         [HttpGet("view/{fileId}")]
         public async Task<IActionResult> ViewFile(int fileId)
         {
             var justificatif = await _sObtenir.Obtenir(fileId);
             if (justificatif == null || string.IsNullOrWhiteSpace(justificatif.StoredFilePath))
             {
                 return NotFound("Justificatif introuvable ou chemin de fichier invalide.");
             }

             // Sanitize and build full path
             var safeRelativePath = justificatif.StoredFilePath.Replace("/", Path.DirectorySeparatorChar.ToString());
             var fullPath = Path.Combine("wwwroot", safeRelativePath);

             if (!System.IO.File.Exists(fullPath))
             {
                 return NotFound($"Fichier non trouvé: {fullPath}");
             }

             var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);

             // Extract friendly name (remove GUID prefix if any)
             var originalName = Path.GetFileNameWithoutExtension(justificatif.StoredFilePath);
             var segments = originalName.Split('_');
             var friendlyName = (segments.Length > 1 ? string.Join("_", segments.Skip(1)) : originalName) + ".pdf";

             // Set inline content disposition (default for File() but explicit here)
             Response.Headers["Content-Disposition"] = $"inline; filename*=UTF-8''{Uri.EscapeDataString(friendlyName)}";

             return File(fileBytes, "application/pdf");
         }


         */

        [HttpGet("download/{fileId}")]
        public async Task<IActionResult> DownloadFile(int fileId)
        {
            var justificatif = await _sObtenir.Obtenir(fileId);
            if (justificatif == null || string.IsNullOrWhiteSpace(justificatif.StoredFilePath))
            {
                return NotFound("Justificatif introuvable ou chemin de fichier invalide.");
            }

            var safeRelativePath = justificatif.StoredFilePath.Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(safeRelativePath) || safeRelativePath.Contains(".."))
            {
                return BadRequest("Chemin de fichier invalide.");
            }
            Console.WriteLine($"Storage root: {justificatif.StoredFilePath}");


            var (fileBytes, contentType) = await _fileStorageService.GetFileAsync(safeRelativePath);
            if (fileBytes == null)
            {
                return NotFound("Fichier non trouvé dans le stockage.");
            }

            var fileName = Path.GetFileName(justificatif.StoredFilePath);
            var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);
            var segments = nameWithoutExtension.Split('_');
            var friendlyName = (segments.Length > 1 ? string.Join("_", segments.Skip(1)) : nameWithoutExtension) + extension;

            return File(fileBytes, contentType ?? "application/octet-stream", friendlyName);
        }

        [HttpGet("view/{fileId}")]
        public async Task<IActionResult> ViewFile(int fileId)
        {
            var justificatif = await _sObtenir.Obtenir(fileId);
            if (justificatif == null || string.IsNullOrWhiteSpace(justificatif.StoredFilePath))
            {
                return NotFound("Justificatif introuvable ou chemin de fichier invalide.");
            }

            var safeRelativePath = justificatif.StoredFilePath.Replace('/', Path.DirectorySeparatorChar);
            if (Path.IsPathRooted(safeRelativePath) || safeRelativePath.Contains(".."))
            {
                return BadRequest("Chemin de fichier invalide.");
            }

            var (fileBytes, contentType) = await _fileStorageService.GetFileAsync(safeRelativePath);
            if (fileBytes == null)
            {
                return NotFound("Fichier non trouvé dans le stockage.");
            }

            var fileName = Path.GetFileName(justificatif.StoredFilePath);
            var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);
            var segments = nameWithoutExtension.Split('_');
            var friendlyName = (segments.Length > 1 ? string.Join("_", segments.Skip(1)) : nameWithoutExtension) + extension;

            Response.Headers["Content-Disposition"] = $"inline; filename*=UTF-8''{Uri.EscapeDataString(friendlyName)}";

            return File(fileBytes, contentType ?? "application/octet-stream");
        }

    }
}


