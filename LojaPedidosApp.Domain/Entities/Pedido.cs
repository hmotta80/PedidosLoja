namespace LojaPedidosApp.Domain.Models.Entities;

public class Pedido
{
    public int Id { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public List<PedidoItem> Itens { get; set; } = new();

}
