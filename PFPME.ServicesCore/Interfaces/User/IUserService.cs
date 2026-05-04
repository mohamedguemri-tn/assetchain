using PFPME.Models.Envoyer.User;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PFPME.Service.Interfaces
{
    public interface IUserService
    {
       // Task<UserOutput> CreateUserAsync(CreateUserInput input);
       // Task<UserOutput> UpdateUserAsync(string userId, UpdateUserRequest request);
        Task<bool> DeleteUserAsync(string userId);
     //   Task<UserOutput> GetUserByIdAsync(string userId);
      //  Task<IEnumerable<UserOutput>> GetAllUsersAsync();
    }
}