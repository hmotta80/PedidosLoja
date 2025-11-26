using LojaPedidosApp.Domain.Models.Entities;

namespace LojaPedidosApp.Domain.Interfaces.Repositories
{
    public interface IProdutoRepository
    {
        Task<int> CreateAsync(Produto entity);
        Task UpdateAsync(Produto entity);
        Task DeleteAsync(int id);
        Task<Produto?> GetByIdAsync(int id);
        Task<IEnumerable<Produto>> GetAllAsync();
        Task<bool> ExistsByNomeAsync(string nome);
    }
}
