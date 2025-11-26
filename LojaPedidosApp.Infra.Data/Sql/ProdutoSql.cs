namespace LojaPedidosApp.Infra.Data.Sql
{
    public static class ProdutoSql
    {
        public const string Insert = @"
            INSERT INTO Produtos (Nome, Descricao, Preco)
            OUTPUT INSERTED.Id
            VALUES (@Nome, @Descricao, @Preco);";

        public const string Update = @"
            UPDATE Produtos
               SET Nome=@Nome, Descricao=@Descricao, Preco=@Preco
             WHERE Id=@Id;";

        public const string Delete = @"DELETE FROM Produtos WHERE Id=@Id;";
        public const string GetById = @"SELECT * FROM Produtos WHERE Id=@Id;";
        public const string GetAll = @"SELECT * FROM Produtos ORDER BY Nome;";
        public const string ExistsByNome = @"SELECT 1 FROM Produtos WHERE Nome=@Nome;";
    }
}
