using Api.Domain.Eccezioni;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api;

/// <summary>Mappa le eccezioni di dominio su risposte HTTP 400 (ProblemDetails) invece di 500.</summary>
public class GestoreEccezioniDominio : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not DominioException) return false;

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Operazione non valida",
            Detail = exception.Message
        };
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}
