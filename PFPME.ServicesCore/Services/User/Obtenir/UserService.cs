//using AutoMapper;
//using PFPME.Models.Obtenir;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace PFPME.ServicesCore.Services.User.Obtenir
//{
//     class UserService
//    {
//        private readonly IUserRepository _userRepository;
//        private readonly IMapper _mapper;

//        public UserService(IUserRepository userRepository, IMapper mapper)
//        {
//            _userRepository = userRepository;
//            _mapper = mapper;
//        }

//        public async Task<UserModel> GetUserByIdAsync(Guid id)
//        {
//            var user = await _userRepository.GetByIdAsync(id);
//            return _mapper.Map<UserModel>(user);
//        }

//        public async Task<IEnumerable<UserModel>> GetAllUsersAsync()
//        {
//            var users = await _userRepository.GetAllAsync();
//            return _mapper.Map<IEnumerable<UserModel>>(users);
//        }
//    }
//}
