using GFM.EF.Template.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GFM.EF.Template.Infrastructure.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.HasIndex(c => c.Email)
            .IsUnique();
            
        builder.Property(c => c.Telefono)
            .HasMaxLength(20);
            
        builder.Property(c => c.FechaCreacion)
            .IsRequired();
            
        builder.Property(c => c.Activo)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.HasMany(c => c.OrdenesCompra)
            .WithOne(o => o.Cliente)
            .HasForeignKey(o => o.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}