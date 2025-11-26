namespace LojaPedidosApp.Infra.Data.Sql
{
    public static class PedidoSql
    {
        public const string Insert = @"
            INSERT INTO Pedidos (CriadoEm)
            OUTPUT INSERTED.Id
            VALUES (@CriadoEm);";

        public const string GetById = @"SELECT * FROM Pedidos WHERE Id=@Id;";
        public const string GetAll = @"SELECT * FROM Pedidos ORDER BY Id DESC;";

        public const string GetByIdWithItems = @"
            SELECT * FROM Pedidos WHERE Id=@Id;
            SELECT * FROM PedidoItens WHERE PedidoId=@Id;";
    }
}
