namespace LojaPedidosApp.Infra.Data.Sql
{
    public static class PedidoItemSql
    {
        public const string Insert = @"
            INSERT INTO PedidoItens (PedidoId, ProdutoId, Quantidade, PrecoUnitario)
            VALUES (@PedidoId, @ProdutoId, @Quantidade, @PrecoUnitario);";

        public const string GetByPedidoId = @"SELECT * FROM PedidoItens WHERE PedidoId=@PedidoId;";
        public const string DeleteByPedidoId = @"DELETE FROM PedidoItens WHERE PedidoId=@PedidoId;";
    }
}
