using Dapper;
using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Models.Entities;
using LojaPedidosApp.Infra.Data.Contexts;
using LojaPedidosApp.Infra.Data.Sql;

namespace LojaPedidosApp.Infra.Data.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly DapperContext _ctx;
        public PedidoRepository(DapperContext ctx) => _ctx = ctx;

        public async Task<int> CreateAsync(Pedido entity)
        {
            if (entity.Itens == null || entity.Itens.Count == 0) throw new ArgumentException("Pedido deve conter ao menos 1 item.");

            using var conn = _ctx.CreateConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                var pedidoId = await conn.ExecuteScalarAsync<int>(
                    PedidoSql.Insert, new { entity.CriadoEm }, tran);

                foreach (var it in entity.Itens)
                {
                    it.PedidoId = pedidoId;
                    await conn.ExecuteAsync(PedidoItemSql.Insert, it, tran);
                }

                tran.Commit();
                return pedidoId;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }


        public async Task<Pedido?> GetByIdAsync(int id)
        {
            using var conn = _ctx.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Pedido>(PedidoSql.GetById, new { Id = id });
        }

        public async Task<IEnumerable<Pedido>> GetAllAsync()
        {
            using var conn = _ctx.CreateConnection();
            return await conn.QueryAsync<Pedido>(PedidoSql.GetAll);
        }

        public async Task<Pedido?> GetByIdWithItemsAsync(int id)
        {
            using var conn = _ctx.CreateConnection();
            using var multi = await conn.QueryMultipleAsync(PedidoSql.GetByIdWithItems, new { Id = id });
            var pedido = await multi.ReadFirstOrDefaultAsync<Pedido>();
            if (pedido != null)
                pedido.Itens = (await multi.ReadAsync<PedidoItem>()).ToList();
            return pedido;
        }
    }
}
