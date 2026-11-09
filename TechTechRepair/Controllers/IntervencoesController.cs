using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechTechRepair.Data;
using TechTechRepair.Models;

namespace TechTechRepair.Controllers;

[Authorize]
public class IntervencoesController : Controller
{
    private readonly ApplicationDbContext _db;

    public IntervencoesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Create(int reparacaoId)
    {
        var reparacao = await _db.Reparacoes.FindAsync(reparacaoId);
        if (reparacao == null) return NotFound();

        var intervencao = new Intervencao
        {
            ReparacaoId = reparacaoId,
            DataIntervencao = DateTime.Now
        };

        ViewData["ReparacaoId"] = reparacaoId;
        ViewData["ReparacaoNumero"] = reparacao.Id;
        return View(intervencao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,ReparacaoId,DataIntervencao,DescricaoTrabalho,PecasUtilizadas,TempoTrabalho,CustoPecas,CustoMaoObra,Observacoes")] Intervencao intervencao)
    {
        if (ModelState.IsValid)
        {
            _db.Add(intervencao);
            await _db.SaveChangesAsync();
            return RedirectToAction("Details", "Reparacoes", new { id = intervencao.ReparacaoId });
        }

        ViewData["ReparacaoId"] = intervencao.ReparacaoId;
        var reparacao = await _db.Reparacoes.FindAsync(intervencao.ReparacaoId);
        ViewData["ReparacaoNumero"] = reparacao?.Id;
        return View(intervencao);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var intervencao = await _db.Intervencoes.FindAsync(id);
        if (intervencao == null) return NotFound();

        ViewData["ReparacaoId"] = intervencao.ReparacaoId;
        var reparacao = await _db.Reparacoes.FindAsync(intervencao.ReparacaoId);
        ViewData["ReparacaoNumero"] = reparacao?.Id;
        return View(intervencao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ReparacaoId,DataIntervencao,DescricaoTrabalho,PecasUtilizadas,TempoTrabalho,CustoPecas,CustoMaoObra,Observacoes")] Intervencao intervencao)
    {
        if (id != intervencao.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(intervencao);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_db.Intervencoes.Any(i => i.Id == intervencao.Id))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction("Details", "Reparacoes", new { id = intervencao.ReparacaoId });
        }

        ViewData["ReparacaoId"] = intervencao.ReparacaoId;
        var reparacao = await _db.Reparacoes.FindAsync(intervencao.ReparacaoId);
        ViewData["ReparacaoNumero"] = reparacao?.Id;
        return View(intervencao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var intervencao = await _db.Intervencoes.FindAsync(id);
        if (intervencao == null) return NotFound();

        var reparacaoId = intervencao.ReparacaoId;
        _db.Intervencoes.Remove(intervencao);
        await _db.SaveChangesAsync();

        return RedirectToAction("Details", "Reparacoes", new { id = reparacaoId });
    }
}
