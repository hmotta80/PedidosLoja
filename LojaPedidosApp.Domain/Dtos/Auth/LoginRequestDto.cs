namespace LojaPedidosApp.Domain.Dtos.Auth
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = "";
        public string Senha { get; set; } = "";
    }
}
