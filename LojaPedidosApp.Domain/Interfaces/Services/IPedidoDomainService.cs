using LojaPedidosApp.Domain.Models.Dtos.Pedido;

namespace LojaPedidosApp.Domain.Interfaces.Services
{
    public interface IPedidoDomainService
    {
        Task<CreatePedidoResponseDto> CreateAsync(CreatePedidoRequestDto request);
    }
}
