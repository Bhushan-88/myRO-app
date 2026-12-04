using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MyStayRo.Api.Data.Entities;

namespace MyStayRo.Api.Services;

public class JwtTokenService(IConfiguration config)
{
  public string CreateToken(AppUser user)
  {
    var jwt = config.GetSection("Jwt");
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var expires = DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpiresMinutes"] ?? "480"));

    var claims = new[]
    {
      new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
      new Claim(JwtRegisteredClaimNames.Email, user.Email),
      new Claim(ClaimTypes.Name, user.FullName),
      new Claim("role", user.Role),
    };

    var token = new JwtSecurityToken(
      issuer: jwt["Issuer"],
      audience: jwt["Audience"],
      claims: claims,
      expires: expires,
      signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}