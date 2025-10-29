using AutoMapper;
using Data.Interfaces;
using Data.Services.Interfaces;
using Entity.DTOs;
using Entity.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user != null ? _mapper.Map<UserDto>(user) : null;
        }

        public async Task<UserDto> RegisterAsync(UserRegisterDto dto)
        {
            var user = _mapper.Map<User>(dto);
            user.Active = true;
            user.RegisterDate = DateTime.UtcNow;

            // 🔒 Aquí deberías hashear la contraseña antes de guardar (PasswordHasher)
            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null) return null;

            // 🔒 Comparar contraseñas hasheadas (pendiente)
            if (user.Password != dto.Password)
                return null;

            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _userRepository.DeleteAsync(id);
            if (result)
                await _userRepository.SaveChangesAsync();

            return result;
        }
    }
}
