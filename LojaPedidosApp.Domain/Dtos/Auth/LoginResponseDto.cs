namespace LojaPedidosApp.Domain.Dtos.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = "";
        public DateTime ExpiresAtUtc { get; set; }
        public string Nome { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
