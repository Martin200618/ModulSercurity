using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Models
{
    public class RolUser
    {
        public int Id { get; set; }
        public int RolId { get; set; }
        public Rol Rol { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
