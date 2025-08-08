using CleanArch_WebAPI.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch_WebAPI.Application.Interfaces
{
    public interface IUserService
    {
        Task<Guid> CreateUserAsync(UserDto user);
        Task<UserDto?> GetUserByIdAsync(Guid id);
    }
}
