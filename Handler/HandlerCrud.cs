
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TestApp.Models;
using TestApp.Data;
using TestApp.HandlerCrud;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
class HandlerCrud : IHandlerCrud
{
    private readonly ApplicationDbContext _db;
    public HandlerCrud(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TicketDetail>> Index()
    {
        var ticketDetails = await _db.TicketDetail.ToListAsync();
        return ticketDetails;
    }



    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var ticket = _db.TicketDetail.Find(id);
            if (ticket == null)
            {
                return new NotFoundResult();
            }
            else
            {
                _db.TicketDetail.Remove(ticket);
                await _db.SaveChangesAsync();
                return new OkResult();
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<TicketDetail> Details(int id)
    {
        try
        {
            var ticket = await _db.TicketDetail.FirstOrDefaultAsync(m => m.Id == id);
            if (ticket == null)
            {
                throw new Exception("Ticket not found");
            }
            return ticket;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<IActionResult> Edit(TicketDetail ticket)
    {
        try
        {
            _db.TicketDetail.Update(ticket);
            await _db.SaveChangesAsync();
            return new OkResult();
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<IActionResult> Create(TicketDetail ticket)
    {
        try
        {
            _db.TicketDetail.Add(ticket);
            await _db.SaveChangesAsync();
            return new OkResult();
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
