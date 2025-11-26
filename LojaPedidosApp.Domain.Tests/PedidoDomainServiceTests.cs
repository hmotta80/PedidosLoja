using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Interfaces.Services;
using LojaPedidosApp.Domain.Models.Dtos.Pedido;
using LojaPedidosApp.Domain.Models.Entities;
using LojaPedidosApp.Domain.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace LojaPedidosApp.Domain.Tests
{
    public class PedidoDomainServiceTests
    {
        private readonly Mock<IPedidoRepository> _pedidoRepoMock;
        private readonly Mock<IProdutoRepository> _produtoRepoMock;
        private readonly IPedidoDomainService _service;

        public PedidoDomainServiceTests()
        {
            _pedidoRepoMock = new Mock<IPedidoRepository>();
            _produtoRepoMock = new Mock<IProdutoRepository>();

            _service = new PedidoDomainService(
                _produtoRepoMock.Object,
                _pedidoRepoMock.Object
            );
        }

        [Fact]
        public async Task CreateAsync_DeveCriarPedido_ComItensValidos()
        {

            var request = new CreatePedidoRequestDto
            {
                Itens = new List<CreatePedidoItemRequestDto>
                {
                    new CreatePedidoItemRequestDto { ProdutoId = 1, Quantidade = 2 },
                    new CreatePedidoItemRequestDto { ProdutoId = 2, Quantidade = 1 }
                }
            };


            _produtoRepoMock.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Produto { Id = 1, Nome = "Produto 1", Preco = 10m });

            _produtoRepoMock.Setup(r => r.GetByIdAsync(2))
                .ReturnsAsync(new Produto { Id = 2, Nome = "Produto 2", Preco = 5m });


            _pedidoRepoMock.Setup(r => r.CreateAsync(It.IsAny<Pedido>()))
                .ReturnsAsync(123);


            var result = await _service.CreateAsync(request);


            Assert.NotNull(result);
            Assert.Equal(123, result.PedidoId);
            Assert.Equal(2, result.Itens.Count);

            _pedidoRepoMock.Verify(r => r.CreateAsync(It.IsAny<Pedido>()), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_DeveLancarExcecao_SeQuantidadeForZeroOuNegativa()
        {
            var request = new CreatePedidoRequestDto
            {
                Itens = new List<CreatePedidoItemRequestDto>
                {
                    new CreatePedidoItemRequestDto { ProdutoId = 1, Quantidade = 0 }
                }
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
        }

        [Fact]
        public async Task CreateAsync_DeveLancarExcecao_SeProdutoNaoExistir()
        {

            var request = new CreatePedidoRequestDto
            {
                Itens = new List<CreatePedidoItemRequestDto>
                {
                    new CreatePedidoItemRequestDto { ProdutoId = 999, Quantidade = 1 }
                }
            };


            _produtoRepoMock.Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Produto?)null);

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(request));
        }
    }
}
