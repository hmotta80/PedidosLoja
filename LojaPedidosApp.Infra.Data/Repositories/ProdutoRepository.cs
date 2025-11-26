using Dapper;
using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Models.Entities;
using LojaPedidosApp.Infra.Data.Contexts;
using LojaPedidosApp.Infra.Data.Sql;

namespace LojaPedidosApp.Infra.Data.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly DapperContext _ctx;
        public ProdutoRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<int> CreateAsync(Produto entity)
        {
            using var conn = _ctx.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(ProdutoSql.Insert, entity);
        }

        public async Task UpdateAsync(Produto entity)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(ProdutoSql.Update, entity);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(ProdutoSql.Delete, new { Id = id });
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            using var conn = _ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Produto>(ProdutoSql.GetById, new { Id = id });
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<Produto>(ProdutoSql.GetAll);
        }

        public async Task<bool> ExistsByNomeAsync(string nome)
        {
            using var conn = _ctx.CreateConnection();
            var r = await conn.ExecuteScalarAsync<int?>(ProdutoSql.ExistsByNome, new { Nome = nome });
            return r.HasValue;
        }
    }
}
