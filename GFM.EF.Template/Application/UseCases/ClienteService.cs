using GFM.EF.Template.Application.DTOs;
using GFM.EF.Template.Application.Interfaces;
using GFM.EF.Template.Domain.Entities;
using GFM.EF.Template.Domain.Interfaces;

namespace GFM.EF.Template.Application.UseCases;

public class ClienteService : IClienteService
{
    private readonly IRepository<Cliente> _repository;
    
    public ClienteService(IRepository<Cliente> repository)
    {
        _repository = repository;
    }
    
    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var cliente = await _repository.GetByIdAsync(id);
        if (cliente == null) return null;
        
        return MapToDto(cliente);
    }
    
    public async Task<IEnumerable<ClienteDto>> GetAllAsync()
    {
        var clientes = await _repository.GetAllAsync();
        return clientes.Select(MapToDto);
    }
    
    public async Task<ClienteDto> CreateAsync(CreateClienteDto dto)
    {
        var cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Email = dto.Email,
            Telefono = dto.Telefono,
            FechaCreacion = DateTime.UtcNow,
            Activo = true
        };
        
        await _repository.AddAsync(cliente);
        await _repository.SaveChangesAsync();
        
        return MapToDto(cliente);
    }
    
    public async Task<ClienteDto?> UpdateAsync(int id, UpdateClienteDto dto)
    {
        var cliente = await _repository.GetByIdAsync(id);
        if (cliente == null) return null;
        
        cliente.Nombre = dto.Nombre;
        cliente.Email = dto.Email;
        cliente.Telefono = dto.Telefono;
        cliente.Activo = dto.Activo;
        
        await _repository.UpdateAsync(cliente);
        await _repository.SaveChangesAsync();
        
        return MapToDto(cliente);
    }
    
    public async Task<bool> DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
        return await _repository.SaveChangesAsync();
    }
    
    private static ClienteDto MapToDto(Cliente cliente)
    {
        return new ClienteDto
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            FechaCreacion = cliente.FechaCreacion,
            Activo = cliente.Activo
        };
    }
}