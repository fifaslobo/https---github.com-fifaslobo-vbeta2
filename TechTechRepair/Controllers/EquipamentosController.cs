using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechTechRepair.Data;
using TechTechRepair.Models;

namespace TechTechRepair.Controllers;

[Authorize]
public class EquipamentosController : Controller
{
    private readonly ApplicationDbContext _db;

    public EquipamentosController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var equipamento = await _db.Equipamentos
            .Include(e => e.Cliente)
            .Include(e => e.Reparacoes)
            .ThenInclude(r => r.Tecnico)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipamento == null) return NotFound();

        return View(equipamento);
    }
}
