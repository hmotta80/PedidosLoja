namespace LojaPedidosApp.Domain.Models.Dtos.Pedido;

public class PedidoListItemResponseDto
{
    public int Id { get; set; }
    public DateTime CriadoEm { get; set; }
    public decimal Total { get; set; }
}
