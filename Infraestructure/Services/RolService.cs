using AutoMapper;
using Data.Interfaces;
using Data.Services.Interfaces;
using Entity.DTOs;
using Entity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Services
{
    public class RolService : IRolService
    {
        private readonly IRolRepository _rolRepository;
        private readonly IMapper _mapper;

        public RolService(IRolRepository rolRepository, IMapper mapper)
        {
            _rolRepository = rolRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RolDto>> GetAllAsync()
        {
            var roles = await _rolRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<RolDto>>(roles);
        }

        public async Task<RolDto?> GetByIdAsync(int id)
        {
            var rol = await _rolRepository.GetByIdAsync(id);
            return rol != null ? _mapper.Map<RolDto>(rol) : null;
        }

        public async Task<RolDto> CreateAsync(RolDto dto)
        {
            var rol = _mapper.Map<Rol>(dto);
            await _rolRepository.AddAsync(rol);
            await _rolRepository.SaveChangesAsync();

            return _mapper.Map<RolDto>(rol);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _rolRepository.DeleteAsync(id);
            if (result)
                await _rolRepository.SaveChangesAsync();

            return result;
        }
    }
}
