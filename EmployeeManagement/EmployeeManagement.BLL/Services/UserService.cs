using EmployeeManagement.BLL.Interfaces;
using EmployeeManagement.DAL.Interfaces;
using EmployeeManagement.Models.DTOs;
using EmployeeManagement.BLL.Helpers;
using BCrypt.Net;

namespace EmployeeManagement.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Task<int> CreateUser(UserDTO user)   
        {
           
            user.Password = EncryptionHelper.Encrypt(user.Password);

            user.CreatedDate = DateTime.Now;

            return Task.FromResult(_userRepository.Insert(user));
        }
    }
}
