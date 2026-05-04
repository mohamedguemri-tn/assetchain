using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using PFPME.ServicesCore.Interfaces.FileStorage.Obtenir;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Services.FileStorage.Obtenir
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

        public async Task<(byte[]? fileBytes, string? contentType)> GetFileAsync(string filePath)
        {
            var fullPath = Path.Combine(_storageRoot, filePath);
            if (!File.Exists(fullPath)) return (null, null);

            var fileBytes = await File.ReadAllBytesAsync(fullPath);

            // Optionally detect MIME type by extension, example basic:
            var extension = Path.GetExtension(fullPath).ToLowerInvariant();
            string contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };

            return (fileBytes, contentType);
        }



    }
}
