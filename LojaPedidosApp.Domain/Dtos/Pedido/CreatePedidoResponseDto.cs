namespace LojaPedidosApp.Domain.Models.Dtos.Pedido;

public class CreatePedidoResponseDto
{
    public int PedidoId { get; set; }
    public DateTime CriadoEm { get; set; }
    public List<PedidoItemResponseDto> Itens { get; set; } = new();
    public decimal Total => Itens.Sum(x => x.Total);
}
