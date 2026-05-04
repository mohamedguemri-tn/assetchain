using Microsoft.AspNetCore.Http;
using PFPME.Helpers.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.Models.Obtenir
{
    public class JustificatifModel : IAuditableModel
    {
        public int id { get; set; }
        public string DocumentType { get; set; }
        public IFormFile File { get; set; }
        public string FileName { get; set; }
        public string StoredFilePath { get; set; } 
        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; } = "Admin";
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

    }
}
