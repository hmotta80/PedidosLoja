namespace LojaPedidosApp.Domain.Models.Dtos.Pedido;

public class PedidoItemResponseDto
{
    public int ProdutoId { get; set; }
    public string? ProdutoNome { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Total => PrecoUnitario * Quantidade;
}
