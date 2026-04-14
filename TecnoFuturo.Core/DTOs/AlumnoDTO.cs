using TecnoFuturo.Core.Helpers;

namespace TecnoFuturo.Core.DTOs;

public record AlumnoDTO(string Nif, string Nombre, string Email, string Direccion, string Telefono, int CentroId, string CicloFormativoId) : IInfoDetallada
{
    public string ObtenerFicha()
    {
        return ($" -> Centro: {CentroId}\n" +
                $" -> Ciclo: {CicloFormativoId}\n" +
                $" -> Direccion: {Direccion}\n" +
                $" -> Telefono: {Telefono}");
    }
}