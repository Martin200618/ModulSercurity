using Entity.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto> RegisterAsync(UserRegisterDto dto);
        Task<UserDto?> LoginAsync(LoginDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
