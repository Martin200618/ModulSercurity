using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Business
{
    public class UserBusiness : IBusiness<UserDto>
    {
        private readonly UserRepository _userRepository;
        private readonly IToken _tokenService;

        public UserBusiness(UserRepository userRepository, IToken tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var result = new List<UserDto>();

            foreach (var u in users)
            {
                result.Add(new UserDto
                {
                    Id = u.Id,
                    Email = u.Email,
                    PersonId = u.PersonId
                });
            }

            return result;
        }

        public async Task<UserDto> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                PersonId = user.PersonId
            };
        }

        public async Task<UserDto> CreateAsync(UserDto dto)
        {
            var entity = new User
            {
                Email = dto.Email,
                Password = dto.Password,
                PersonId = dto.PersonId
            };

            var created = await _userRepository.CreateAsync(entity);
            dto.Id = created.Id;

            return dto;
        }

        public async Task<UserDto> UpdateAsync(int id, UserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            user.Email = dto.Email;
            user.PersonId = dto.PersonId;

            await _userRepository.UpdateAsync(user);
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }
    }
}
