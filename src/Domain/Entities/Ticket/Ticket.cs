using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using OpsPilot.Domain.Entities.Comment;

namespace OpsPilot.Domain.Entities.Ticket
{
    public class Ticket : BaseAuditableEntity
    {
        public readonly List<Comments> _comments = new();
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public TicketStatus Status { get; private set; } = TicketStatus.Open;
        public Guid? AssignedToId { get; private set; }

        public IReadOnlyCollection<Comments> Comments => _comments.AsReadOnly();

        private Ticket() { }

        public Ticket(string title, string description, Guid? createdBy)
        {
            Title = title;
            Description = description;
            CreatedBy = createdBy;
        }

        public void AssignTo(Guid userId)
        {
            AssignedToId = userId;
            Status = TicketStatus.InProgress;
        }

        public void Close()
        {
            Status = TicketStatus.Closed;
        }

        public void AddComment(Comments comment)
        {
            _comments.Add(comment);
        }
    }
}
