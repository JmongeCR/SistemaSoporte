namespace Soporte.Abstracciones.DTOs;

public class TicketPublicoConfirmacionDto
{
    public int Id { get; init; }
    public string Asunto { get; init; } = string.Empty;
    public bool UsuarioExistente { get; init; }
    public bool CuentaCreada { get; init; }
    public string? CorreoCuenta { get; init; }
}
