namespace Api.Auth;

public class OpzioniJwt
{
    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "cars-api";
    public string Audience { get; set; } = "cars-client";
    public int OreValidita { get; set; } = 8;
}
