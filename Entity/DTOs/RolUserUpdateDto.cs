using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs
{
    public class RolUserUpdateDto
    {
        public int UserId { get; set; }
        public List<int> RolIds { get; set; } = new();
    }
}
