using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Interfaces.FileStorage.Obtenir
{
    public interface IFileStorageService
    {
        Task<(byte[]? fileBytes, string? contentType)> GetFileAsync(string relativePath);


    }
}
