using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechTechRepair.Data;
using TechTechRepair.Models;

namespace TechTechRepair.Controllers;

[Authorize]
public class ReparacoesController : Controller
{
    private readonly ApplicationDbContext _db;

    public ReparacoesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(
        string? pesquisa,
        EstadoReparacao? estado,
        int? tecnicoId,
        DateTime? dataDe,
        DateTime? dataAte)
    {
        var query = _db.Reparacoes
            .Include(r => r.Equipamento)
            .ThenInclude(e => e.Cliente)
            .Include(r => r.Tecnico)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(pesquisa))
        {
            var termo = pesquisa.Trim();
            query = query.Where(r =>
                r.DescricaoAvaria.Contains(termo) ||
                r.Equipamento.Marca.Contains(termo) ||
                r.Equipamento.Modelo != null && r.Equipamento.Modelo.Contains(termo) ||
                r.Equipamento.Cliente.Nome.Contains(termo));
        }

        if (estado.HasValue)
        {
            query = query.Where(r => r.Estado == estado.Value);
        }

        if (tecnicoId.HasValue)
        {
            query = query.Where(r => r.TecnicoId == tecnicoId.Value);
        }

        if (dataDe.HasValue)
        {
            query = query.Where(r => r.DataEntrada >= dataDe.Value);
        }

        if (dataAte.HasValue)
        {
            query = query.Where(r => r.DataEntrada <= dataAte.Value);
        }

        var reparacoes = await query
            .OrderByDescending(r => r.DataEntrada)
            .ToListAsync();

        ViewData["Pesquisa"] = pesquisa;
        ViewData["Estado"] = estado;
        ViewData["TecnicoId"] = tecnicoId;
        ViewData["DataDe"] = dataDe?.ToString("yyyy-MM-dd");
        ViewData["DataAte"] = dataAte?.ToString("yyyy-MM-dd");
        ViewData["Tecnicos"] = new SelectList(
            await _db.Tecnicos.OrderBy(t => t.Nome).ToListAsync(), "Id", "Nome", tecnicoId);
        ViewData["Estados"] = new SelectList(
            Enum.GetValues<EstadoReparacao>()
                .Select(e => new { Value = (int)e, Nome = EstadoNome(e) }),
            "Value", "Nome", estado);

        return View(reparacoes);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var reparacao = await _db.Reparacoes
            .Include(r => r.Equipamento)
            .ThenInclude(e => e.Cliente)
            .Include(r => r.Tecnico)
            .Include(r => r.Intervencoes)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reparacao == null) return NotFound();

        return View(reparacao);
    }

    public async Task<IActionResult> Create()
    {
        await PopularListas();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EquipamentoId,DescricaoAvaria,DataEntrada,TecnicoId,Estado,Observacoes")] Reparacao reparacao)
    {
        if (ModelState.IsValid)
        {
            _db.Add(reparacao);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopularListas(reparacao.EquipamentoId, reparacao.TecnicoId);
        return View(reparacao);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var reparacao = await _db.Reparacoes.FindAsync(id);
        if (reparacao == null) return NotFound();

        await PopularListas(reparacao.EquipamentoId, reparacao.TecnicoId);
        return View(reparacao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,EquipamentoId,DescricaoAvaria,DataEntrada,TecnicoId,Estado,Observacoes,DataConclusao")] Reparacao reparacao)
    {
        if (id != reparacao.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _db.Update(reparacao);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_db.Reparacoes.Any(r => r.Id == reparacao.Id))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        await PopularListas(reparacao.EquipamentoId, reparacao.TecnicoId);
        return View(reparacao);
    }

    public async Task<IActionResult> AlterarEstado(int? id)
    {
        if (id == null) return NotFound();

        var reparacao = await _db.Reparacoes
            .Include(r => r.Equipamento)
            .ThenInclude(e => e.Cliente)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reparacao == null) return NotFound();

        ViewData["Estados"] = new SelectList(
            Enum.GetValues<EstadoReparacao>()
                .Select(e => new { Value = (int)e, Nome = EstadoNome(e) }),
            "Value", "Nome", (int)reparacao.Estado);

        return View(reparacao);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarEstado(int id, EstadoReparacao estado, string? observacoes)
    {
        var reparacao = await _db.Reparacoes.FindAsync(id);
        if (reparacao == null) return NotFound();

        reparacao.Estado = estado;

        if (estado == EstadoReparacao.Concluida || estado == EstadoReparacao.Entregue)
        {
            reparacao.DataConclusao = DateTime.Now;
        }
        else
        {
            reparacao.DataConclusao = null;
        }

        if (!string.IsNullOrWhiteSpace(observacoes))
        {
            reparacao.Observacoes = observacoes;
        }

        _db.Update(reparacao);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopularListas(int? equipamentoId = null, int? tecnicoId = null)
    {
        ViewData["Equipamentos"] = new SelectList(
            await _db.Equipamentos
                .Include(e => e.Cliente)
                .OrderBy(e => e.Marca)
                .ThenBy(e => e.Modelo)
                .Select(e => new { e.Id, Descricao = $"{e.Marca} {e.Modelo} - {e.Cliente.Nome}" })
                .ToListAsync(), "Id", "Descricao", equipamentoId);

        ViewData["Tecnicos"] = new SelectList(
            await _db.Tecnicos.Where(t => t.Ativo).OrderBy(t => t.Nome).ToListAsync(), "Id", "Nome", tecnicoId);

        ViewData["Estados"] = new SelectList(
            Enum.GetValues<EstadoReparacao>()
                .Select(e => new { Value = (int)e, Nome = EstadoNome(e) }),
            "Value", "Nome");
    }

    private static string EstadoNome(EstadoReparacao e) => e switch
    {
        EstadoReparacao.AguardarDiagnostico => "A aguardar diagnóstico",
        EstadoReparacao.EmReparacao => "Em reparação",
        EstadoReparacao.AguardarPecas => "A aguardar peças",
        EstadoReparacao.Concluida => "Concluída",
        EstadoReparacao.Entregue => "Entregue ao cliente",
        _ => e.ToString()
    };
}
