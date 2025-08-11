using GFM.EF.Template.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GFM.EF.Template.Infrastructure.Data.Configurations;

public class OrdenCompraConfiguration : IEntityTypeConfiguration<OrdenCompra>
{
    public void Configure(EntityTypeBuilder<OrdenCompra> builder)
    {
        builder.HasKey(o => o.Id);
        
        builder.Property(o => o.NumeroOrden)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.HasIndex(o => o.NumeroOrden)
            .IsUnique();
            
        builder.Property(o => o.FechaOrden)
            .IsRequired();
            
        builder.Property(o => o.MontoTotal)
            .IsRequired()
            .HasPrecision(18, 2);
            
        builder.Property(o => o.Estado)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(o => o.FechaCreacion)
            .IsRequired();
            
        builder.HasOne(o => o.Cliente)
            .WithMany(c => c.OrdenesCompra)
            .HasForeignKey(o => o.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}