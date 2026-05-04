using Microsoft.AspNetCore.Http;
using PFPME.Models.Envoyer;
using PFPME.Models.Obtenir;
using PFPME.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Interfaces.Justificatif.Obtenir
{
    public interface IJustificatifService
    {
        Task<List<JustificatifModel>> ObtenirTous();
        Task<JustificatifModel> Obtenir(int id);
        Task<List<JustificatifModel>> ObtenirParPme(int idPme);
        Task<List<JustificatifModel>> ObtenirParUtilisateur(string idUser);
        



        }
    }
