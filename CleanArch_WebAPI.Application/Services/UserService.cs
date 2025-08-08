using CleanArch_WebAPI.Application.DTO;
using CleanArch_WebAPI.Application.Interfaces;
using CleanArch_WebAPI.Domain.Entities;
using CleanArch_WebAPI.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch_WebAPI.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Guid> CreateUserAsync(UserDto user)
        {
            var entity = new User
            {
                Id = Guid.NewGuid(),
                Name = user.Name,
                Email = user.Email
            };

            await _userRepository.AddAsync(entity);
            return entity.Id;
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            return user == null ? null : new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }
    }
}
