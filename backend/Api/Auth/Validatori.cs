using System.Text.RegularExpressions;

namespace Api.Auth;

public static class Validatori
{
    // Username: minuscole, cifre, punto e underscore (glossario), 3-32 caratteri.
    private static readonly Regex UsernameRegex = new("^[a-z0-9._]{3,32}$", RegexOptions.Compiled);

    public static bool UsernameValido(string username) => UsernameRegex.IsMatch(username);

    // R05N: minimo 8 caratteri, almeno una maiuscola e un carattere speciale.
    public static bool PasswordValida(string password) =>
        password.Length >= 8 && password.Any(char.IsUpper) && password.Any(c => !char.IsLetterOrDigit(c));
}
