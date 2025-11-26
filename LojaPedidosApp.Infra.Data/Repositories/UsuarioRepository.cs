using Dapper;
using LojaPedidosApp.Domain.Interfaces.Repositories;
using LojaPedidosApp.Domain.Models.Entities;
using System.Data;

namespace LojaPedidosApp.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly IDbConnection _conn;

    public UsuarioRepository(IDbConnection conn)
    {
        _conn = conn;
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        const string sql = @"SELECT Id, Nome, Email, SenhaHash
                             FROM Usuarios
                             WHERE Email = @email";

        return await _conn.QueryFirstOrDefaultAsync<Usuario>(sql, new { email });
    }
}
