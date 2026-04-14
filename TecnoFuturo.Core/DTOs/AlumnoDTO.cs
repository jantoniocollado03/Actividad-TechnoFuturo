namespace TecnoFuturo.Core.DTOs;

public record AlumnoDTO
{
    public string Nif  { get; init; } = null;
    public string Nombre { get; init; } = null;
    public string? Email { get; init; }
    public string? Direccion { get; init; }
}