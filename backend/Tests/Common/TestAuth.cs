using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Tests.Common;

public static class TestAuth
{
    /// <summary>Imposta sul controller un utente autenticato (claim "sub") per i test diretti.</summary>
    public static T ConUtente<T>(this T controller, int utenteId) where T : ControllerBase
    {
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(new[] { new Claim("sub", utenteId.ToString()) }, "test"));
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = principal } };
        return controller;
    }
}
