using PFPME.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PFPME.ServicesCore.Interfaces.Mailing.Ajouter
{
    public interface IMailingService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendAccountPendingEmailAsync(string toEmail);
        Task SendAccountApprovalEmailAsync(PFPmeUser user, string token);
        Task SendAccountRejectionEmailAsync(string email, string reason);
        Task SendPasswordResetEmailAsync(PFPmeUser user, string token);
        Task sendPmeApprovalEmail(string email);
    }
}
