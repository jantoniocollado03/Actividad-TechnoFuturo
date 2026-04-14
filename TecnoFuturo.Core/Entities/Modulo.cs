using TecnoFuturo.Core.Helpers;

namespace TecnoFuturo.Core.Entities;

public class Modulo : IInfoDetallada
{
    public string CicloFormativoId { get; set; } = null!;
    public int ModuloId { get; set; }
    public string? Nombre { get; set; }
    public int Horas { get; set; }
    public string? ProfesorNif { get; set; }

    public string ObtenerFicha()
    {
        return ($" -> CicloId: {CicloFormativoId}\n "+
                $" -> ModuloId: { ModuloId}\n "+
                $" -> Nombre Ciclo: {Nombre}\n "+
                $" -> Horas: {Horas:N0}\n "+
                $" -> Profesor: {ProfesorNif}");
    }
}