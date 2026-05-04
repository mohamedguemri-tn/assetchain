using PFPME.Helpers.Models;
using System;

namespace PFPME.Models.Obtenir
{
    public class PendingUserModel : IAuditableModel
    {
        public Guid Id { get; set; } 
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateOnly Birthday { get; set; }
        public string Role { get; set; }

        public DateTime DahCreation { get; set; }
        public string UtilsCreation { get; set; }
        public DateTime? DahModification { get; set; }
        public string? UtilsModification { get; set; } = string.Empty;

        public PendingUserModel() { }

        public PendingUserModel(
            Guid id,
            string userName,
            string email,
            string firstName,
            string lastName,
            DateOnly birthday,
            string role,
            DateTime dahCreation,
            string utilsCreation,
            DateTime? dahModification = null,
            string? utilsModification = "")
        {
            Id = id;
            UserName = userName;
            Email = email;
            FirstName = firstName;
            LastName = lastName;
            Birthday = birthday;
            Role = role;
            DahCreation = dahCreation;
            UtilsCreation = utilsCreation;
            DahModification = dahModification;
            UtilsModification = utilsModification ?? string.Empty;
        }

        public PendingUserModel(Guid id, string? userName, string? email, string firstName, string lastName, DateOnly birthday, string role, DateTime dahCreation)
        {
            Id = id;
            UserName = userName;
            Email = email;
            FirstName = firstName;
            LastName = lastName;
            Birthday = birthday;
            Role = role;
            DahCreation = dahCreation;
        }

    }
}
