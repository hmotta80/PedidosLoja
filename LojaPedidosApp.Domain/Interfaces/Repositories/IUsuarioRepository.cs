using LojaPedidosApp.Domain.Models.Entities;

namespace LojaPedidosApp.Domain.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetByEmailAsync(string email);
    }
}
