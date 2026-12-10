namespace Soporte.Abstracciones.DTOs;

public class TicketPublicoConfirmacionDto
{
    public int Id { get; init; }
    public string Asunto { get; init; } = string.Empty;
    public bool UsuarioAsociado { get; init; }
}
