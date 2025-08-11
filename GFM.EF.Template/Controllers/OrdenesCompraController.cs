using GFM.EF.Template.Application.DTOs;
using GFM.EF.Template.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GFM.EF.Template.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdenesCompraController : ControllerBase
{
    private readonly IOrdenCompraService _ordenCompraService;
    
    public OrdenesCompraController(IOrdenCompraService ordenCompraService)
    {
        _ordenCompraService = ordenCompraService;
    }
    
    /// <summary>
    /// Obtiene todas las órdenes de compra
    /// </summary>
    /// <returns>Lista de órdenes de compra</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrdenCompraDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<OrdenCompraDto>>> GetAll()
    {
        var ordenes = await _ordenCompraService.GetAllAsync();
        return Ok(ordenes);
    }
    
    /// <summary>
    /// Obtiene una orden de compra por ID
    /// </summary>
    /// <param name="id">ID de la orden</param>
    /// <returns>Orden de compra encontrada</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrdenCompraDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenCompraDto>> GetById(int id)
    {
        var orden = await _ordenCompraService.GetByIdAsync(id);
        if (orden == null)
            return NotFound();
            
        return Ok(orden);
    }
    
    /// <summary>
    /// Crea una nueva orden de compra
    /// </summary>
    /// <param name="dto">Datos de la orden a crear</param>
    /// <returns>Orden de compra creada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(OrdenCompraDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrdenCompraDto>> Create(CreateOrdenCompraDto dto)
    {
        var orden = await _ordenCompraService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = orden.Id }, orden);
    }
    
    /// <summary>
    /// Actualiza una orden de compra existente
    /// </summary>
    /// <param name="id">ID de la orden</param>
    /// <param name="dto">Datos actualizados de la orden</param>
    /// <returns>Orden de compra actualizada</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(OrdenCompraDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrdenCompraDto>> Update(int id, UpdateOrdenCompraDto dto)
    {
        var orden = await _ordenCompraService.UpdateAsync(id, dto);
        if (orden == null)
            return NotFound();
            
        return Ok(orden);
    }
    
    /// <summary>
    /// Elimina una orden de compra
    /// </summary>
    /// <param name="id">ID de la orden a eliminar</param>
    /// <returns>NoContent si fue exitoso</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _ordenCompraService.DeleteAsync(id);
        if (!result)
            return NotFound();
            
        return NoContent();
    }
}