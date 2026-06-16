namespace Api.Domain.Eccezioni;

/// <summary>Base delle eccezioni di dominio: violazioni di invarianti/precondizioni del modello.</summary>
public abstract class DominioException : Exception
{
    protected DominioException(string message) : base(message) { }
}
