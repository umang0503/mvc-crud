using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using TestApp.Models;
namespace TestApp.HandlerCrud;
public interface IHandlerCrud
{
    public  Task<IEnumerable<TicketDetail>> Index();
    public Task<IActionResult> Delete(int id);
    public Task<TicketDetail> Details(int id);
    public Task<IActionResult> Edit(TicketDetail ticket);
    public Task<IActionResult> Create(TicketDetail ticket);

}