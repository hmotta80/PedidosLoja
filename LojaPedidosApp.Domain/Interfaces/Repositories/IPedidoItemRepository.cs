using LojaPedidosApp.Domain.Models.Entities;

namespace LojaPedidosApp.Domain.Interfaces.Repositories
{
    public interface IPedidoItemRepository
    {
        Task AddAsync(PedidoItem entity);
        Task AddManyAsync(IEnumerable<PedidoItem> entities);

        Task<IEnumerable<PedidoItem>> GetByPedidoIdAsync(int pedidoId);
        Task DeleteByPedidoIdAsync(int pedidoId);
    }
}
