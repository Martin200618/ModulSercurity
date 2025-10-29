using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Models
{
    public class FormModule
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public Form Form { get; set; } = null!;
        public int ModuleId { get; set; }
        public Module Module { get; set; } = null!;
    }
}
