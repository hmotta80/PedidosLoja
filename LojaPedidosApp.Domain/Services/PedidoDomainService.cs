using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Interfaces.Services;
using LojaPedidosApp.Domain.Models.Dtos.Pedido;
using LojaPedidosApp.Domain.Models.Entities;

namespace LojaPedidosApp.Domain.Services
{
    public class PedidoDomainService : IPedidoDomainService
    {
        private readonly IProdutoRepository _produtoRepo;
        private readonly IPedidoRepository _pedidoRepo;

        public PedidoDomainService(IProdutoRepository produtoRepo, IPedidoRepository pedidoRepo)
        {
            _produtoRepo = produtoRepo;
            _pedidoRepo = pedidoRepo;
        }

        public async Task<CreatePedidoResponseDto> CreateAsync(CreatePedidoRequestDto request)
        {
            if (request is null) throw new ArgumentNullException(nameof(request));
            if (request.Itens is null || request.Itens.Count == 0) throw new ArgumentException("Pedido deve conter ao menos 1 item.");

            var itensValidos = new List<PedidoItem>();
            var itensResp = new List<PedidoItemResponseDto>();

            foreach (var dto in request.Itens)
            {
                if (dto.ProdutoId <= 0)
                    throw new ArgumentException("Produto inválido.");
                if (dto.Quantidade <= 0)
                    throw new ArgumentException("Quantidade deve ser maior que zero.");

                var produto = await _produtoRepo.GetByIdAsync(dto.ProdutoId)
                              ?? throw new InvalidOperationException($"Produto {dto.ProdutoId} não encontrado.");

                itensValidos.Add(new PedidoItem
                {
                    ProdutoId = produto.Id,
                    Quantidade = dto.Quantidade,
                    PrecoUnitario = produto.Preco
                });

                itensResp.Add(new PedidoItemResponseDto
                {
                    ProdutoId = produto.Id,
                    ProdutoNome = produto.Nome,
                    Quantidade = dto.Quantidade,
                    PrecoUnitario = produto.Preco
                });
            }

            var pedido = new Pedido
            {
                CriadoEm = DateTime.UtcNow,
                Itens = itensValidos
            };

            var pedidoId = await _pedidoRepo.CreateAsync(pedido);

            return new CreatePedidoResponseDto
            {
                PedidoId = pedidoId,
                CriadoEm = pedido.CriadoEm,
                Itens = itensResp
            };
        }
    }
}
