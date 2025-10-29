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
    public class RolRepository : GenericRepository<Rol>, IRolRepository
    {
        public RolRepository(SecurityContext context) : base(context) { }

        public new async Task<IEnumerable<Rol>> GetAllAsync()
        {
            return await _context.rols
                .Include(r => r.RolUsers)
                .ThenInclude(ru => ru.User)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
