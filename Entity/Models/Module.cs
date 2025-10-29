using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Models
{
    public class Module
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Relación 1-N con FormModule
        public ICollection<FormModule> ModuleForms { get; set; } = new List<FormModule>();
    }
}
