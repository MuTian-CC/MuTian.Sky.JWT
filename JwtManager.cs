using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MuTian.Sky.JWT.Interfaces;
using MuTian.Sky.JWT.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MuTian.Sky.JWT
{
    public class JwtManager : IJwtManager
    {
        public IConfiguration Configuration { set; get; }

        public string CreateToken<T>(ModelClaimValue<T> claimValue)
        {
            var claims = GetClaims(claimValue);
            //生成密钥
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: Configuration["Jwt:Issuer"],
                audience: Configuration["Jwt:Audience"],
                expires: GetJwtExpires(),
                signingCredentials: creds,
                claims: claims
                );
            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
            return accessToken;
        }

        private List<Claim> GetClaims<T>(ModelClaimValue<T> claimValue)
        {
            Type obj = claimValue.GetType();
            var properties = obj.GetProperties(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            List<Claim> claims = new List<Claim>();
            foreach (var item in properties)
            {
                //判断是否泛型类型
                string key = item.Name, value;
                string? val = item.GetValue(claimValue)?.ToString();
                value = val ?? string.Empty;
                claims.Add(new Claim(key, value));
            }
            return claims;
        }

        private DateTime GetJwtExpires()
        {
            var expirationTime = Convert.ToInt32(Configuration["Jwt:ExpirationTime"]);
            switch (Configuration["Jwt:ExpirationUnit"])
            {
                case "Day":
                    return DateTime.Now.AddDays(expirationTime);
                case "Hour":
                    return DateTime.Now.AddHours(expirationTime);
                case "Minute":
                    return DateTime.Now.AddMinutes(expirationTime);
                case "Second":
                    return DateTime.Now.AddSeconds(expirationTime);
                default:
                    throw new ArgumentException("appSetting info field ExpirationUnit is null");
            }
        }
    }
}
