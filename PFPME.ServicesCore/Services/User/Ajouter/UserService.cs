//using AutoMapper;
//using Microsoft.Extensions.Logging;
//using PFPME.Helpers.Enums;
//using PFPME.Models.Envoyer;
//using PFPME.Persistence.Entities;
//using PFPME.Persistence.Interfaces;
//using PFPME.Service.Interfaces;
//using PFPME.ServicesCore.Interfaces.User.Ajouter;
//using PFPME.ServicesCore.Interfaces.User.Modifier;
//using System.Data;
//using System.Text;

//namespace PFPME.ServicesCore.Services.User.Ajouter
//{
//    public class UserAddService(
//        ILogger<UserAddService> logger,
//        IUnitOfWork unitOfWork,
//        IMapper mapper) : IUserService
//    {
//        private readonly ILogger<UserAddService> _logger = logger;
//        private readonly IUnitOfWork _unitOfWork = unitOfWork;
//        private readonly IMapper _mapper = mapper;

//        public async Task<DbResult> AddUserAsync(UserModel model)
//        {
//            _logger.LogInformation("Ajout d'un utilisateur");
//            DbResult result = DbResult.ERROR;

//            try
//            {
//                var user = _mapper.Map<PFPmeUser>(model);
//                user.PasswordHash = Encoding.UTF8.GetBytes(BCrypt.Net.BCrypt.HashPassword(model.Password));
//                _unitOfWork.PFPmeUserRepository.Creer(user);
//                result = await _unitOfWork.SaveChangesAsyncExceptionHandler();
//            }
//            catch (DataException e)
//            {
//                _logger.LogError(e, "Erreur lors de l'ajout de l'utilisateur");
//            }

//            return result;
//        }
//    }
//}