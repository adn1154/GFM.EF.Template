using GFM.EF.Template.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GFM.EF.Template.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<OrdenCompra> OrdenesCompra { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}