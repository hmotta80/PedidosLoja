namespace LojaPedidosApp.Domain.Dtos.Produto;

public class CreateProdutoRequestDto
{
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
}
