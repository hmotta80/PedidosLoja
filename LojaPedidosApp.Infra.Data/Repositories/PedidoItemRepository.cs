using Dapper;
using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Models.Entities;
using LojaPedidosApp.Infra.Data.Contexts;
using LojaPedidosApp.Infra.Data.Sql;

namespace LojaPedidosApp.Infra.Data.Repositories
{
    public class PedidoItemRepository : IPedidoItemRepository
    {
        private readonly DapperContext _ctx;
        public PedidoItemRepository(DapperContext ctx) => _ctx = ctx;

        public async Task AddAsync(PedidoItem entity)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(PedidoItemSql.Insert, entity);
        }

        public async Task AddManyAsync(IEnumerable<PedidoItem> items)
        {
            using var conn = _ctx.CreateConnection();
            using var tran = conn.BeginTransaction();
            try
            {
                foreach (var it in items)
                    await conn.ExecuteAsync(PedidoItemSql.Insert, it, tran);
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<PedidoItem>> GetByPedidoIdAsync(int pedidoId)
        {
            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<PedidoItem>(PedidoItemSql.GetByPedidoId, new { PedidoId = pedidoId });
        }

        public async Task DeleteByPedidoIdAsync(int pedidoId)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync(PedidoItemSql.DeleteByPedidoId, new { PedidoId = pedidoId });
        }
    }
}
