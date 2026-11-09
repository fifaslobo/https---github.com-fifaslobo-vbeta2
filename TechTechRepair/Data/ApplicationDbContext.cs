using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechTechRepair.Models;

namespace TechTechRepair.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Equipamento> Equipamentos { get; set; }
    public DbSet<Tecnico> Tecnicos { get; set; }
    public DbSet<Reparacao> Reparacoes { get; set; }
    public DbSet<Intervencao> Intervencoes { get; set; }
}
