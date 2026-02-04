using HelpDesk.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.DAL
{
    public class TicketRepository : ITicketRepository
    {
        private readonly HelpDeskDbContext _context;

        public TicketRepository(HelpDeskDbContext context)
        {
            _context = context;
        }

        public List<Ticket> GetAll(string? status = null, int? categoryId = null, string? keyword = null)
        {
            var tickets = _context.Tickets
                .Include(m => m.Category)
                .Include(m => m.AssignedEmployee)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                tickets = tickets.Where(m => m.Status == status);

            if (categoryId.HasValue)
                tickets = tickets.Where(m => m.CategoryId == categoryId);

            if (!string.IsNullOrEmpty(keyword))
                tickets = tickets.Where(m => m.IssueTitle.Contains(keyword) || 
                                             (m.AssignedEmployee != null && m.AssignedEmployee.FullName.Contains(keyword)));

            return tickets.ToList();
        }

        public void Add(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
        }

        public void Update(Ticket ticket)
        {
            var existing = _context.Tickets.Find(ticket.Id);
            if (existing == null) return;

            _context.Entry(existing).CurrentValues.SetValues(ticket);

           
            existing.AssignedEmployee = null;
        }


        public List<Ticket> Get(string? status, int? categoryId, string? keyword)
        {
            var query = _context.Tickets
                .Include(t => t.Category)
                .Include(t => t.AssignedEmployee)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId);

            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(t =>
                    t.IssueTitle.Contains(keyword) ||
                    t.Description.Contains(keyword));

            return query.ToList();
        }


        public void Delete(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket != null)
                _context.Tickets.Remove(ticket);
        }

        public void DeleteAll()
        {
            _context.Tickets.RemoveRange(_context.Tickets);
        }


        public int Save()
        {
            return _context.SaveChanges();
        }

        public Ticket? GetById(int id)
        {
            return _context.Tickets
                .Include(t => t.Category)
                .Include(t => t.AssignedEmployee)
                .FirstOrDefault(t => t.Id == id);
        }

        public void Delete(Ticket ticket)
        {
            _context.Tickets.Remove(ticket);
        }

        public Ticket Get(int id)
        {
            throw new NotImplementedException();
        }
    }
}
