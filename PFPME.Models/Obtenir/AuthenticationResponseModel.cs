namespace PFPME.Models.Obtenir
{
    public class AuthenticationResponseModel
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime Expiration { get; set; }
        public string UserName { get; set; }
        public List<string> Roles { get; set; }
    }
} 