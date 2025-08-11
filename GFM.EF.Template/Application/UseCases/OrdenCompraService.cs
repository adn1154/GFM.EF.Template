using GFM.EF.Template.Application.DTOs;
using GFM.EF.Template.Application.Interfaces;
using GFM.EF.Template.Domain.Entities;
using GFM.EF.Template.Domain.Interfaces;
using GFM.EF.Template.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GFM.EF.Template.Application.UseCases;

public class OrdenCompraService : IOrdenCompraService
{
    private readonly IRepository<OrdenCompra> _repository;
    private readonly AppDbContext _context;
    
    public OrdenCompraService(IRepository<OrdenCompra> repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }
    
    public async Task<OrdenCompraDto?> GetByIdAsync(int id)
    {
        var orden = await _context.OrdenesCompra
            .Include(o => o.Cliente)
            .FirstOrDefaultAsync(o => o.Id == id);
            
        if (orden == null) return null;
        
        return MapToDto(orden);
    }
    
    public async Task<IEnumerable<OrdenCompraDto>> GetAllAsync()
    {
        var ordenes = await _context.OrdenesCompra
            .Include(o => o.Cliente)
            .ToListAsync();
            
        return ordenes.Select(MapToDto);
    }
    
    public async Task<OrdenCompraDto> CreateAsync(CreateOrdenCompraDto dto)
    {
        var orden = new OrdenCompra
        {
            ClienteId = dto.ClienteId,
            NumeroOrden = dto.NumeroOrden,
            FechaOrden = dto.FechaOrden,
            MontoTotal = dto.MontoTotal,
            Estado = "Pendiente",
            FechaCreacion = DateTime.UtcNow
        };
        
        await _repository.AddAsync(orden);
        await _repository.SaveChangesAsync();
        
        var ordenCreada = await GetByIdAsync(orden.Id);
        return ordenCreada!;
    }
    
    public async Task<OrdenCompraDto?> UpdateAsync(int id, UpdateOrdenCompraDto dto)
    {
        var orden = await _repository.GetByIdAsync(id);
        if (orden == null) return null;
        
        orden.FechaOrden = dto.FechaOrden;
        orden.MontoTotal = dto.MontoTotal;
        orden.Estado = dto.Estado;
        
        await _repository.UpdateAsync(orden);
        await _repository.SaveChangesAsync();
        
        return await GetByIdAsync(id);
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
        return await _repository.SaveChangesAsync();
    }
    
    private static OrdenCompraDto MapToDto(OrdenCompra orden)
    {
        return new OrdenCompraDto
        {
            Id = orden.Id,
            ClienteId = orden.ClienteId,
            NumeroOrden = orden.NumeroOrden,
            FechaOrden = orden.FechaOrden,
            MontoTotal = orden.MontoTotal,
            Estado = orden.Estado,
            FechaCreacion = orden.FechaCreacion,
            ClienteNombre = orden.Cliente?.Nombre
        };
    }
}