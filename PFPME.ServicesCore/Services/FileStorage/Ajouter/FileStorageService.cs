using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PFPME.ServicesCore.Interfaces.FileStorage.Ajouter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Services.FileStorage.Ajouter
{
    public class FileStorageService : IFileStorageService
    {

        private readonly string _storageRoot;

        public FileStorageService(IConfiguration configuration)
        {
            _storageRoot = configuration["Storage:LocalRootPath"] ?? throw new ArgumentNullException("Storage:LocalRootPath");

            if (!Directory.Exists(_storageRoot))
                Directory.CreateDirectory(_storageRoot);
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string contentType)
        {
            var uniqueName = $"{Guid.NewGuid()}_{fileName}";
            var filePath = Path.Combine(_storageRoot, uniqueName);

            using var output = new FileStream(filePath, FileMode.Create);
            await fileStream.CopyToAsync(output);

            return uniqueName;
        }
    }
}
