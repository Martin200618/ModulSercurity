using Data.Interfaces;
using Entity.Context;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(SecurityContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.users
                .Include(u => u.Person)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public new async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.users
                .Include(u => u.Person)
                .Include(u => u.RolUsers)
                .ThenInclude(ru => ru.Rol)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
