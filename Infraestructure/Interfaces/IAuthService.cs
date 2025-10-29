using Entity.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto?> AuthenticateAsync(LoginDto dto);
        Task<string?> GenerateJwtTokenAsync(UserDto user);
    }
}
