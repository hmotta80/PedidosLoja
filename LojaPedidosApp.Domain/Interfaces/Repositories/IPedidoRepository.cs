using LojaPedidosApp.Domain.Models.Entities;

namespace LojaPedidosApp.Domain.Interfaces.Repositories
{
    public interface IPedidoRepository
    {
        Task<int> CreateAsync(Pedido entity);
        Task<Pedido?> GetByIdAsync(int id);
        Task<IEnumerable<Pedido>> GetAllAsync();

        Task<Pedido?> GetByIdWithItemsAsync(int id);
    }
}
