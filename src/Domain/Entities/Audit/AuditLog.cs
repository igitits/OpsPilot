using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpsPilot.Domain.Entities.Audit
{
    public class AuditLog : BaseAuditableEntity
    {
        public Guid UserId { get; private set; }
        public string EntityName { get; private set; } = string.Empty;
        public Guid EntityId { get; private set; }
        public string Action { get; set; } = string.Empty;

        private AuditLog() { }

        public AuditLog(
            Guid userId, 
            string entityName, 
            Guid entityId, 
            string action, 
            DateTimeOffset created)
        {
            UserId = userId;
            EntityName = entityName;
            EntityId = entityId;
            Action = action;
            Created = created;
        }
    }
}
