using System.Text;
using System.Text.Json.Serialization;
using Api.Adapters;
using Api.Auth;
using Api.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Validazione automatica degli input: i 400 da DataAnnotations diventano un ProblemDetails leggibile.
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(o =>
{
    o.InvalidModelStateResponseFactory = ctx =>
    {
        var dettaglio = string.Join(" ", ctx.ModelState.Values
            .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = 400,
            Title = "Dati non validi",
            Detail = string.IsNullOrWhiteSpace(dettaglio) ? "Richiesta non valida." : dettaglio,
        });
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Persistenza: EF Core + PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default non configurata.");
builder.Services.AddDbContext<ContestoCarSharing>(opt => opt.UseNpgsql(connectionString));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Pagamento: adapter simulato in locale (DIP — sostituibile col provider reale)
builder.Services.AddScoped<IServizioPagamento, SimulatorePagamenti>();

// Autenticazione: JWT + hashing password
var opzioniJwt = builder.Configuration.GetSection("Jwt").Get<OpzioniJwt>() ?? new OpzioniJwt();
if (string.IsNullOrWhiteSpace(opzioniJwt.Key))
    throw new InvalidOperationException("Jwt:Key non configurata.");
builder.Services.AddSingleton(opzioniJwt);
builder.Services.AddSingleton<IHasherPassword, HasherPassword>();
builder.Services.AddSingleton<IGeneratoreToken, GeneratoreToken>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.MapInboundClaims = false;
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = opzioniJwt.Issuer,
            ValidAudience = opzioniJwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opzioniJwt.Key))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<Api.GestoreEccezioniDominio>();

var app = builder.Build();

// Applica le migrazioni allo startup (prototipo a nodo singolo).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ContestoCarSharing>();
    db.Database.Migrate();
}

app.UseExceptionHandler();

// Swagger abilitato sempre: è l'interfaccia di collaudo del prototipo.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
