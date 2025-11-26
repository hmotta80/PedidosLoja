using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Interfaces.Services;
using LojaPedidosApp.Domain.Models.Dtos.Pedido;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LojaPedidosApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoDomainService _service;
        private readonly IPedidoRepository _pedidoRepo;
        private readonly IProdutoRepository _produtoRepo;

        public PedidosController(IPedidoDomainService service, IPedidoRepository pedidoRepo, IProdutoRepository produtoRepo)
        {
            _service = service;
            _pedidoRepo = pedidoRepo;
            _produtoRepo = produtoRepo;
        }


        [HttpPost]
        public async Task<ActionResult<CreatePedidoResponseDto>> Create([FromBody] CreatePedidoRequestDto request)
        {
            var resp = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(Details), new { id = resp.PedidoId }, resp);
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<PedidoListItemResponseDto>>> GetAll()
        {
            var pedidos = await _pedidoRepo.GetAllAsync();

            var list = new List<PedidoListItemResponseDto>();
            foreach (var p in pedidos)
            {
                var full = await _pedidoRepo.GetByIdWithItemsAsync(p.Id);
                var total = full?.Itens?.Sum(i => i.PrecoUnitario * i.Quantidade) ?? 0m;

                list.Add(new PedidoListItemResponseDto
                {
                    Id = p.Id,
                    CriadoEm = p.CriadoEm,
                    Total = total
                });
            }

            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PedidoDetailsResponseDto>> Details(int id)
        {
            var pedido = await _pedidoRepo.GetByIdWithItemsAsync(id);
            if (pedido is null) return NotFound();

            var itens = new List<PedidoItemResponseDto>();
            foreach (var it in pedido.Itens)
            {
                var prod = await _produtoRepo.GetByIdAsync(it.ProdutoId);
                itens.Add(new PedidoItemResponseDto
                {
                    ProdutoId = it.ProdutoId,
                    ProdutoNome = prod?.Nome,
                    Quantidade = it.Quantidade,
                    PrecoUnitario = it.PrecoUnitario
                });
            }

            var resp = new PedidoDetailsResponseDto
            {
                Id = pedido.Id,
                CriadoEm = pedido.CriadoEm,
                Itens = itens
            };
            return Ok(resp);
        }
    }
}
