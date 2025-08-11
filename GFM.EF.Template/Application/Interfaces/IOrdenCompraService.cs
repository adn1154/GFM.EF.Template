using GFM.EF.Template.Application.DTOs;

namespace GFM.EF.Template.Application.Interfaces;

public interface IOrdenCompraService
{
    Task<OrdenCompraDto?> GetByIdAsync(int id);
    Task<IEnumerable<OrdenCompraDto>> GetAllAsync();
    Task<OrdenCompraDto> CreateAsync(CreateOrdenCompraDto dto);
    Task<OrdenCompraDto?> UpdateAsync(int id, UpdateOrdenCompraDto dto);
    Task<bool> DeleteAsync(int id);
}