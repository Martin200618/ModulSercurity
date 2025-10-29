using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool Active { get; set; } = true;
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public int PersonId { get; set; }
        public Person Person { get; set; } = null!;

        public ICollection<RolUser> RolUsers { get; set; } = new List<RolUser>();
    }
}
