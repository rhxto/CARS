using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Domain;
using Microsoft.IdentityModel.Tokens;

namespace Api.Auth;

public interface IGeneratoreToken
{
    string Genera(Utente utente);
}

public class GeneratoreToken : IGeneratoreToken
{
    private readonly OpzioniJwt _opz;

    public GeneratoreToken(OpzioniJwt opz) => _opz = opz;

    public string Genera(Utente utente)
    {
        var chiave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opz.Key));
        var credenziali = new SigningCredentials(chiave, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, utente.Id.ToString()),
            new Claim("username", utente.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(
            issuer: _opz.Issuer,
            audience: _opz.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(_opz.OreValidita),
            signingCredentials: credenziali);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
