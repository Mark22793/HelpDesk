using HelpDesk.DAL;
using HelpDesk.DTO;
using HelpDesk.Model;

namespace HelpDesk.BLL
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;

        public TicketService(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public List<DTO.Ticket> GetAll(string? status, int? category, string? keyword)
        {
            return _ticketRepository.GetAll(status, category, keyword)
                .Select(t => new DTO.Ticket
                {
                    Id = t.Id,
                    IssueTitle = t.IssueTitle,
                    Description = t.Description,
                    Category = t.Category.Name,
                    AssignedEmployee = t.AssignedEmployee?.FullName,
                    Status = t.Status,
                    DateCreated = t.DateCreated
                })
                .ToList();
        }

        public (bool isOk, string message) Add(Model.Ticket ticket)
        {
            return ValidateAndSave(ticket, isUpdate: false);
        }

        public (bool isOk, string message) Update(Model.Ticket updated)
        {
            var existing = _ticketRepository.GetById(updated.Id);
            if (existing == null)
                return (false, "Ticket not found.");

            
            existing.IssueTitle = updated.IssueTitle;
            existing.Description = updated.Description;
            existing.CategoryId = updated.CategoryId;
            existing.AssignedEmployeeId = updated.AssignedEmployeeId;
            existing.Status = updated.Status;

            _ticketRepository.Save();
            return (true, "Ticket updated successfully.");
        }



        public (bool isOk, string message) Delete(int id)
        {
            var ticket = _ticketRepository.GetById(id);
            if (ticket == null)
                return (false, "Ticket not found.");

            _ticketRepository.Delete(id);
            _ticketRepository.Save();

            return (true, "Ticket deleted successfully.");
        }


        public (bool isOk, string message) DeleteAll()
        {
            if (!_ticketRepository.GetAll().Any())
                return (false, "No tickets to delete.");

            _ticketRepository.DeleteAll();
            _ticketRepository.Save();

            return (true, "All tickets deleted successfully.");
        }

        

        private (bool isOk, string message) ValidateAndSave(Model.Ticket ticket, bool isUpdate)
        {
            if (string.IsNullOrWhiteSpace(ticket.IssueTitle))
                return (false, "Issue Title is required.");

            if (ticket.CategoryId == null || ticket.CategoryId == 0)
                return (false, "Category is required.");

            string[] validStatus = { "New", "In Progress", "Resolved", "Closed" };
            if (!validStatus.Contains(ticket.Status))
                return (false, "Invalid status.");

            if (ticket.Status == "Resolved" || ticket.Status == "Closed")
            {
                if (ticket.AssignedEmployeeId == null)
                    return (false, "Assigned employee required.");

                if (string.IsNullOrWhiteSpace(ticket.ResolutionNotes))
                    return (false, "Resolution notes required.");

                ticket.DateResolved = DateTime.Now;

                if (ticket.DateResolved < ticket.DateCreated)
                    return (false, "Invalid resolve date.");
            }
            else
            {
                ticket.DateResolved = null;
                ticket.ResolutionNotes = null;
            }

            if (!isUpdate)
                ticket.DateCreated = DateTime.Now;

            _ticketRepository.Save();
            return (true, isUpdate ? "Ticket updated." : "Ticket added.");
        }

        (bool isOk, string message) ITicketService.DeleteAll()
        {
            var tickets = _ticketRepository.GetAll(null, null, null);

            if (!tickets.Any())
                return (false, "No tickets to delete.");

            foreach (var t in tickets)
                _ticketRepository.Delete(t);

            _ticketRepository.Save();
            return (true, "All tickets deleted successfully.");
        }
        
    }
}
