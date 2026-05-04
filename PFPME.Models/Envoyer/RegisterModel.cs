using Microsoft.AspNetCore.Http;
using PFPME.Helpers.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace PFPME.Models.Envoyer
{
    public class RegisterModel : IAuditableModel
    {
        [Required(ErrorMessage = "L'email est requis.")]
        [EmailAddress(ErrorMessage = "Format d'email invalide.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Le numéro de téléphone est requis.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "Le numéro de téléphone doit contenir exactement 8 chiffres.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Le mot de passe est requis.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$",
    ErrorMessage = "Le mot de passe doit contenir une majuscule, une minuscule et un chiffre.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "La date de naissance est requise.")]
        public DateOnly Birthday { get; set; }

        [Required(ErrorMessage = "Le prénom est requis.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Le prénom doit contenir entre 2 et 50 caractères.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Le rôle demandé est requis.")]
        public string RequestedRole { get; set; }

        public bool isProprietaire { get; set; }
        public int? SelectedPmeId { get; set; }
        public ProprietaireModel? PmeData { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }

        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public List<JustificatifUploadModel> Justificatifs { get; set; }

        public RegisterModel(string email, string phoneNumber, string password, string firstName, string lastName, string utilsCreation, string RequestedRole)
        {
            Email = email;
            PhoneNumber = phoneNumber;
            Password = password;
            FirstName = firstName;
            LastName = lastName;

            RequestedRole = RequestedRole;

            DahCreation = DateTime.UtcNow;
            UtilsCreation = utilsCreation;

            DahModification = null;
            UtilsModification = string.Empty;
        }

        public RegisterModel() { }
    }
}
