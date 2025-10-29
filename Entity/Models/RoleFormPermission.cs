using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Models
{
    public class RolFormPermission
    {
        public int Id { get; set; }

        public int RolId { get; set; }
        public Rol Rol { get; set; } = null!;

        public int FormId { get; set; }
        public Form Form { get; set; } = null!;

        public int PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;
    }
}
