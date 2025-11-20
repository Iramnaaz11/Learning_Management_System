namespace LMS.Application.DTOs.Auth
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public DateTime AccessTokenExpires { get; set; }
        public string Role { get; set; } = "";
    }
}
