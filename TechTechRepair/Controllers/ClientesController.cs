using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechTechRepair.Data;
using TechTechRepair.Models;

namespace TechTechRepair.Controllers;

[Authorize]
public class ClientesController : Controller
{
    private readonly ApplicationDbContext _db;

    public ClientesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? pesquisa)
    {
        var query = _db.Clientes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            var termo = pesquisa.Trim();
            query = query.Where(c =>
                c.Nome.Contains(termo) ||
                (c.Nif != null && c.Nif.Contains(termo)) ||
                (c.Telefone != null && c.Telefone.Contains(termo)) ||
                (c.Email != null && c.Email.Contains(termo)) ||
                (c.Morada != null && c.Morada.Contains(termo)));
        }

        var clientes = await query.OrderBy(c => c.Nome).ToListAsync();
        ViewData["Pesquisa"] = pesquisa;
        return View(clientes);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _db.Clientes
            .Include(c => c.Equipamentos)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente == null) return NotFound();

        return View(cliente);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Nif,Telefone,Email,Morada,DataRegisto")] Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            cliente.DataRegisto = DateTime.Now;
            _db.Add(cliente);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(cliente);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente == null) return NotFound();

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Nif,Telefone,Email,Morada,DataRegisto")] Cliente cliente)
    {
        if (id != cliente.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(cliente);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_db.Clientes.Any(c => c.Id == cliente.Id))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(cliente);
    }
}
