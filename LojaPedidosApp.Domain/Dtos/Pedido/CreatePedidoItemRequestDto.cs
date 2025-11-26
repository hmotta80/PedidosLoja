namespace LojaPedidosApp.Domain.Models.Dtos.Pedido;

public class CreatePedidoItemRequestDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
