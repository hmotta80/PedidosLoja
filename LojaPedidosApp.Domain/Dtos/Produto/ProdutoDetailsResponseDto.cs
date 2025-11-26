namespace LojaPedidosApp.Domain.Dtos.Produto;

public class ProdutoDetailsResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
}
