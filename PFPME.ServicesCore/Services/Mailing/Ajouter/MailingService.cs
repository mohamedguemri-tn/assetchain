using Microsoft.Extensions.Configuration;
using PFPME.Persistence.Entities;
using PFPME.ServicesCore.Interfaces.Mailing.Ajouter;
using System;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace PFPME.ServicesCore.Services.Mailing.Ajouter
{
    public class MailingService : IMailingService
    {
        private readonly IConfiguration _config;
        private readonly string _frontendBaseUrl;

        public MailingService(IConfiguration config)
        {
            _config = config;
            _frontendBaseUrl = _config.GetSection("Frontend:BaseUrl").Value ?? "http://localhost:4200";
        }

        public Task SendPasswordResetEmailAsync(PFPmeUser user, string token)
        {
            var url =  _frontendBaseUrl;
            var resetLink = $"{url}/reset-password?userId={user.Id}&token={HttpUtility.UrlEncode(token)}";

            return SendTemplateEmailAsync(
                toEmail: user.Email,
                subject: "Réinitialisation de votre mot de passe",
                templateFile: "password-reset.html",
                replacements: new()
                {
                    ["{{FIRST_NAME}}"] = user.FirstName,
                    ["{{RESET_LINK}}"] = resetLink
                });
        }

        public Task SendAccountRejectionEmailAsync(string email, string reason)
        {
            return SendTemplateEmailAsync(
                toEmail: email,
                subject: "Rejet de votre demande de création de compte",
                templateFile: "account-rejection.html",
                replacements: new()
                {
                    ["{{REASON}}"] = System.Net.WebUtility.HtmlEncode(reason)
                });
        }

        public Task SendAccountApprovalEmailAsync(PFPmeUser user, string token)
        {
            var url =  _frontendBaseUrl;
            var activationLink = $"{url}/activate?userId={user.Id}&token={HttpUtility.UrlEncode(token)}";

            return SendTemplateEmailAsync(
                toEmail: user.Email,
                subject: "Activation de votre compte",
                templateFile: "account-approval.html",
                replacements: new()
                {
                    ["{{FIRST_NAME}}"] = user.FirstName,
                    ["{{ACTIVATION_LINK}}"] = activationLink
                });
        }

        public Task SendAccountPendingEmailAsync(string toEmail)
        {
            return SendTemplateEmailAsync(
                toEmail: toEmail,
                subject: "Votre demande de création de compte est en cours",
                templateFile: "account-pending.html");
        }

        private async Task<string> LoadTemplateAsync(string fileName)
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Email template not found: {fullPath}");

            return await File.ReadAllTextAsync(fullPath, Encoding.UTF8);
        }

        private async Task SendTemplateEmailAsync(string toEmail, string subject, string templateFile,
            System.Collections.Generic.Dictionary<string, string>? replacements = null)
        {
            var body = await LoadTemplateAsync(templateFile);

            if (replacements != null)
            {
                foreach (var kv in replacements)
                {
                    body = body.Replace(kv.Key, kv.Value);
                }
            }

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtp = _config.GetSection("SmtpSettings");
            var host = smtp["Host"];
            var port = int.Parse(smtp["Port"]);
            var enableSsl = bool.Parse(smtp["EnableSsl"]);
            var fromEmail = smtp["FromEmail"];

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = true
            };

            using var message = new MailMessage(fromEmail, toEmail, subject, body) { IsBodyHtml = true };
            await client.SendMailAsync(message);
        }


        public Task sendPmeApprovalEmail(string toEmail)
        {
            return SendTemplateEmailAsync(
                toEmail: toEmail,
                subject: "Votre demande de création de compte entreprise a été approvée",
                templateFile: "pme-approved.html");
        }
    }
}
