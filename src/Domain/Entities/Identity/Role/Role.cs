using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpsPilot.Domain.Entities.Identity.Role
{
    public class Role : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        private Role() { }
        public Role(string name)
        {
            Name = name;
        }
    }
}
