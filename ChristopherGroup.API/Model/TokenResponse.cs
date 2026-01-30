namespace ChristopherGroup.API.Model
{
    public class TokenResponse
    {
        public string jwtToken { get; set; }
        public DateTime expirty_time { get; set; }
    }
}
