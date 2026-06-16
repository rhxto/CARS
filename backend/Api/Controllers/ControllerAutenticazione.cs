using Api.Auth;
using Api.Domain;
using Api.Dto;
using Api.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/auth")]
public class ControllerAutenticazione : ControllerBase
{
    private const int SogliaTentativi = 3;
    private static readonly TimeSpan DurataBlocco = TimeSpan.FromMinutes(15);

    private readonly IRepository<Utente> _utenti;
    private readonly IHasherPassword _hasher;
    private readonly IGeneratoreToken _token;

    public ControllerAutenticazione(IRepository<Utente> utenti, IHasherPassword hasher, IGeneratoreToken token)
    {
        _utenti = utenti;
        _hasher = hasher;
        _token = token;
    }

    [HttpPost("register")]
    public async Task<ActionResult<TokenResponse>> Registra(RegistrazioneRequest req)
    {
        if (!Validatori.UsernameValido(req.Username))
            return BadRequest("Username non valido: minuscole, cifre, '.' e '_' (3-32 caratteri).");
        if (!Validatori.PasswordValida(req.Password))
            return BadRequest("Password debole: minimo 8 caratteri, almeno una maiuscola e un carattere speciale.");

        var esistenti = await _utenti.FindAsync(u => u.Username == req.Username);
        if (esistenti.Count > 0)
            return Conflict("Username già in uso.");

        var utente = new Utente(req.Username, _hasher.Hash(req.Password), req.Email, req.Nome, req.Cognome);
        await _utenti.AddAsync(utente);
        await _utenti.SaveChangesAsync();

        return Ok(new TokenResponse(_token.Genera(utente)));
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest req)
    {
        var now = DateTime.UtcNow;
        var utente = (await _utenti.FindAsync(u => u.Username == req.Username)).FirstOrDefault();
        if (utente is null)
            return Unauthorized("Credenziali non valide.");

        if (utente.IsBloccato(now))
            return StatusCode(StatusCodes.Status423Locked, "Account temporaneamente bloccato. Riprova più tardi.");

        if (!_hasher.Verifica(utente.PasswordHash, req.Password))
        {
            utente.RegistraLoginFallito(SogliaTentativi, DurataBlocco, now);
            await _utenti.SaveChangesAsync();
            return Unauthorized("Credenziali non valide.");
        }

        utente.RegistraLoginRiuscito();
        await _utenti.SaveChangesAsync();

        return Ok(new TokenResponse(_token.Genera(utente)));
    }
}
