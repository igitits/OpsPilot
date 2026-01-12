using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR.NotificationPublishers;

namespace OpsPilot.Domain.Entities.Identity
{
    public class User : BaseEntity
    {
        private readonly List<string> _roles = new();
        public string Email { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;

        public IReadOnlyCollection<string> Roles => _roles.AsReadOnly();

        private User() { }

        public User(string email, string fullName)
        {
            Email = email;
            FullName = fullName;
        }

        public void AddRole(string role)
        {
            if (!_roles.Contains(role))
            {
                _roles.Add(role);
            }
        }

    }
}
