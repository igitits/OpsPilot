using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpsPilot.Domain.Entities.Comment
{
    public class Comments : BaseAuditableEntity
    {
        public Guid TicketId { get; private set; }
        public Guid AuthorId { get; private set; }

        public string Content { get; private set; } = string.Empty;

        private Comments() { }

        public Comments(Guid ticketId, Guid authorId, string content, DateTimeOffset created)
        {
            TicketId = ticketId;
            AuthorId = authorId;
            Content = content;
            Created = created;
        }
    }
}
