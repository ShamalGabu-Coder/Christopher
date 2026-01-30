using ChristopherGroup.API.Model;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ChristopherGroup.API.Helper
{
    public static class Extensions
    {
        public static string CreateJwtToken(string userId, string tokenKey, string tokenIssuer, string tokenAudience)
        {
            var claims = CreateClaims(userId);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var nowUtc = DateTime.Now.ToUniversalTime();
            var expires = nowUtc.AddHours(1).ToUniversalTime();

            var token = new JwtSecurityToken(
              tokenIssuer,
              tokenAudience,
              claims,
              expires: expires,
              signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static TokenResponse CreateJwtAccessToken(string userId, string tokenKey, string tokenIssuer, string tokenAudience)
        {
            var claims = CreateClaims(userId);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var nowUtc = DateTime.Now.ToUniversalTime();
            var expires = nowUtc.AddMinutes(5).ToUniversalTime();

            var token = new JwtSecurityToken(
              tokenIssuer,
              tokenAudience,
              claims,
              expires: expires,
              signingCredentials: creds);

            TokenResponse response = new TokenResponse()
            {
                jwtToken = new JwtSecurityTokenHandler().WriteToken(token),
                expirty_time = expires
            };

            return response;
        }

        //public static ClaimsPrincipal ValidateCurrentToken(string token, string tokenKey, string tokenIssuer, string tokenAudience)
        //{
        //    try
        //    {
        //        var mySecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey));
        //        var tokenHandler = new JwtSecurityTokenHandler();
        //        var tokenResponse = tokenHandler.ValidateToken(token, new TokenValidationParameters
        //        {
        //            ValidateIssuerSigningKey = true,
        //            ValidateIssuer = true,
        //            ValidateAudience = true,
        //            ValidIssuer = tokenIssuer,
        //            ValidAudience = tokenAudience,
        //            IssuerSigningKey = mySecurityKey
        //        }, out SecurityToken validatedToken);

        //        return tokenResponse;
        //    }
        //    catch (SecurityTokenExpiredException)
        //    {
        //        throw new Exception("The reset password link has expired.");
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Invalid token: " + ex.Message);
        //    }
        //}

        public static List<Claim> CreateClaims(string userId)
        {
            var claims = new List<Claim>
            {
                new Claim("UserId", userId)
            };
            return claims;
        }

        //public static IEnumerable<Claim> GetClaims(string jwtToken)
        //{
        //    JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
        //    JwtSecurityToken securityToken = (JwtSecurityToken)tokenHandler.ReadToken(jwtToken);
        //    IEnumerable<Claim> claims = securityToken.Claims;
        //    return claims;
        //}
    }
}
