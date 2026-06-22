namespace Semana4_Tarea1.DTOs
{
    public class UserInfoResponse
    {
        public bool IsAuthenticated { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
    }
}