using GFM.EF.Template.Application.DTOs;
using GFM.EF.Template.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GFM.EF.Template.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    
    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }
    
    /// <summary>
    /// Obtiene todos los clientes
    /// </summary>
    /// <returns>Lista de clientes</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClienteDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ClienteDto>>> GetAll()
    {
        var clientes = await _clienteService.GetAllAsync();
        return Ok(clientes);
    }
    
    /// <summary>
    /// Obtiene un cliente por ID
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <returns>Cliente encontrado</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> GetById(int id)
    {
        var cliente = await _clienteService.GetByIdAsync(id);
        if (cliente == null)
            return NotFound();
            
        return Ok(cliente);
    }
    
    /// <summary>
    /// Crea un nuevo cliente
    /// </summary>
    /// <param name="dto">Datos del cliente a crear</param>
    /// <returns>Cliente creado</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteDto>> Create(CreateClienteDto dto)
    {
        var cliente = await _clienteService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }
    
    /// <summary>
    /// Actualiza un cliente existente
    /// </summary>
    /// <param name="id">ID del cliente</param>
    /// <param name="dto">Datos actualizados del cliente</param>
    /// <returns>Cliente actualizado</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ClienteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteDto>> Update(int id, UpdateClienteDto dto)
    {
        var cliente = await _clienteService.UpdateAsync(id, dto);
        if (cliente == null)
            return NotFound();
            
        return Ok(cliente);
    }
    
    /// <summary>
    /// Elimina un cliente
    /// </summary>
    /// <param name="id">ID del cliente a eliminar</param>
    /// <returns>NoContent si fue exitoso</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _clienteService.DeleteAsync(id);
        if (!result)
            return NotFound();
            
        return NoContent();
    }
}