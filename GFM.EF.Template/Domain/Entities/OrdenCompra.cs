namespace GFM.EF.Template.Domain.Entities;

public class OrdenCompra
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string NumeroOrden { get; set; } = string.Empty;
    public DateTime FechaOrden { get; set; }
    public decimal MontoTotal { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public DateTime FechaCreacion { get; set; }
    
    public Cliente Cliente { get; set; } = null!;
}