using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TestApp.Models;
using   TestApp.HandlerCrud;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
namespace TestApp.Controllers;

[Route("/")]
public class HomeController : Controller
{
    private readonly IHandlerCrud _handlerCrud;
    public HomeController(IHandlerCrud handlerCrud)
    {
        _handlerCrud = handlerCrud;
    }
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var ticket = await _handlerCrud.Index();
        return View(ticket);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTicket(int id)
    {
        var ticket = await _handlerCrud.Details(id);
        return View(ticket);
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _handlerCrud.Delete(id);
        return RedirectToAction("Index");
    }
    [HttpPost("edit")]
    public async Task<IActionResult> Edit(TicketDetail ticket)
    {
        var result = await _handlerCrud.Edit(ticket);
        return  RedirectToAction("Index");
    }
    
    [HttpPost("submit")]
    public async Task<IActionResult> Submit(TicketDetail ticket)
    {
        var result = await _handlerCrud.Create(ticket);
         return RedirectToAction("Index");
    }
    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        return View();
    }
}