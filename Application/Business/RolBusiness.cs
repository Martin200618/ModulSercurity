using Bussines.Interfaces;
using Data.Repository;
using Entity.DTOs;
using Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussines.Business
{
    public class RolBusiness : IBusiness<RolDto>
    {
        private readonly RolRepository _rolRepository;

        public RolBusiness(RolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        public async Task<IEnumerable<RolDto>> GetAllAsync()
        {
            var roles = await _rolRepository.GetAllAsync();
            var result = new List<RolDto>();

            foreach (var r in roles)
            {
                result.Add(new RolDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Description = r.Description
                });
            }

            return result;
        }

        public async Task<RolDto> GetByIdAsync(int id)
        {
            var rol = await _rolRepository.GetByIdAsync(id);
            if (rol == null) return null;

            return new RolDto
            {
                Id = rol.Id,
                Name = rol.Name,
                Description = rol.Description
            };
        }

        public async Task<RolDto> CreateAsync(RolDto dto)
        {
            var entity = new Rol
            {
                Name = dto.Name,
                Description = dto.Description
            };

            var created = await _rolRepository.CreateAsync(entity);
            dto.Id = created.Id;

            return dto;
        }

        public async Task<RolDto> UpdateAsync(int id, RolDto dto)
        {
            var rol = await _rolRepository.GetByIdAsync(id);
            if (rol == null) return null;

            rol.Name = dto.Name;
            rol.Description = dto.Description;

            await _rolRepository.UpdateAsync(rol);
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _rolRepository.DeleteAsync(id);
        }
    }
}
