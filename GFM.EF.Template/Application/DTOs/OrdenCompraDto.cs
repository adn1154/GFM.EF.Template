namespace GFM.EF.Template.Application.DTOs;

public class OrdenCompraDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public DateTime FechaOrden { get; set; }
    public decimal MontoTotal { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public string? ClienteNombre { get; set; }
}

public class CreateOrdenCompraDto
{
    public int ClienteId { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public DateTime FechaOrden { get; set; }
    public decimal MontoTotal { get; set; }
}

public class UpdateOrdenCompraDto
{
    public DateTime FechaOrden { get; set; }
    public decimal MontoTotal { get; set; }
    public string Estado { get; set; } = string.Empty;
}