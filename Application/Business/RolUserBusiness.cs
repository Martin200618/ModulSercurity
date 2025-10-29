using Bussines.Interfaces;
using Entity.DTOs;
using Entity.Models;
namespace Bussines.Business
{
    public class RolUserBusiness : IBusiness<RolUserDto>
    {
        private readonly RolUserRepository _rolUserRepository;

        public RolUserBusiness(RolUserRepository rolUserRepository)
        {
            _rolUserRepository = rolUserRepository;
        }

        public async Task<IEnumerable<RolUserDto>> GetAllAsync()
        {
            var list = await _rolUserRepository.GetAllAsync();
            var result = new List<RolUserDto>();

            foreach (var item in list)
            {
                result.Add(new RolUserDto
                {
                    Id = item.Id,
                    RolId = item.RolId,
                    UserId = item.UserId
                });
            }

            return result;
        }

        public async Task<RolUserDto> GetByIdAsync(int id)
        {
            var entity = await _rolUserRepository.GetByIdAsync(id);
            if (entity == null) return null;

            return new RolUserDto
            {
                Id = entity.Id,
                RolId = entity.RolId,
                UserId = entity.UserId
            };
        }

        public async Task<RolUserDto> CreateAsync(RolUserDto dto)
        {
            var entity = new RolUser
            {
                RolId = dto.RolId,
                UserId = dto.UserId
            };

            var created = await _rolUserRepository.CreateAsync(entity);
            dto.Id = created.Id;

            return dto;
        }

        public async Task<RolUserDto> UpdateAsync(int id, RolUserDto dto)
        {
            var entity = await _rolUserRepository.GetByIdAsync(id);
            if (entity == null) return null;

            entity.RolId = dto.RolId;
            entity.UserId = dto.UserId;

            await _rolUserRepository.UpdateAsync(entity);
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _rolUserRepository.DeleteAsync(id);
        }
    }
}
