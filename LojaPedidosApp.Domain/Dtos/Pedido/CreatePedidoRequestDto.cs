namespace LojaPedidosApp.Domain.Models.Dtos.Pedido;

public class CreatePedidoRequestDto
{

    public List<CreatePedidoItemRequestDto> Itens { get; set; } = new();
}
