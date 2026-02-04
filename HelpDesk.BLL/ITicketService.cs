using HelpDesk.Model;
using HelpDesk.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.BLL
{
    public interface ITicketService
    {
        List<HelpDesk.DTO.Ticket> GetAll(string? status, int? category, string? keyword);

        (bool isOk, string message) Add(HelpDesk.Model.Ticket ticket);

        // ✅ THIS MUST MATCH EXACTLY
        (bool isOk, string message) Update(HelpDesk.Model.Ticket ticket);

        (bool isOk, string message) Delete(int id);
        (bool isOk, string message) DeleteAll();
    }
}
