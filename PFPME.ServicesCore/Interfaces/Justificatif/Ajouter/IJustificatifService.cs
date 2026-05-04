using Microsoft.AspNetCore.Http;
using PFPME.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Interfaces.Justificatif.Ajouter
{
    public interface IJustificatifService
    {
        Task<List<PFPMEJustificatif>> UploadJustificatifsAsync(
    List<IFormFile> files,
    string userId,
    int? proprietaireId = null,
    Dictionary<string, string>? documentTypes = null
);
    }
}
