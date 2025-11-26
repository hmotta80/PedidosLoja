using LojaPedidosApp.Domain.Dtos.Produto;
using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LojaPedidosApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]

    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoRepository _repo;
        public ProdutosController(IProdutoRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProdutoListItemResponseDto>>> GetAll()
        {
            var data = await _repo.GetAllAsync();
            var resp = data.Select(p => new ProdutoListItemResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco
            });
            return Ok(resp);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProdutoDetailsResponseDto>> GetById(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p is null) return NotFound();

            return Ok(new ProdutoDetailsResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                Preco = p.Preco
            });
        }

        [HttpPost]
        public async Task<ActionResult<CreateProdutoResponseDto>> Create([FromBody] CreateProdutoRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome)) return BadRequest("Nome é obrigatório.");
            if (dto.Preco < 0) return BadRequest("Preço inválido.");
            if (await _repo.ExistsByNomeAsync(dto.Nome)) return Conflict("Já existe produto com esse nome.");

            var entity = new Produto
            {
                Nome = dto.Nome.Trim(),
                Descricao = dto.Descricao?.Trim(),
                Preco = dto.Preco
            };

            var id = await _repo.CreateAsync(entity);

            var resp = new CreateProdutoResponseDto
            {
                Id = id,
                Nome = entity.Nome,
                Descricao = entity.Descricao,
                Preco = entity.Preco
            };

            return CreatedAtAction(nameof(GetById), new { id }, resp);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateProdutoRequestDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound();

            existing.Nome = dto.Nome?.Trim() ?? existing.Nome;
            existing.Descricao = dto.Descricao?.Trim();
            existing.Preco = dto.Preco;

            await _repo.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound();

            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}
