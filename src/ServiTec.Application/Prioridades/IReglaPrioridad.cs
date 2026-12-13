using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;

namespace ServiTec.Application.Prioridades;

/// <summary>
/// Estrategia individual para determinar la prioridad de una orden de trabajo.
/// </summary>
public interface IReglaPrioridad
{
    int Precedencia { get; }
    string NombreRegla { get; }
    PrioridadOrden PrioridadResultante { get; }

    bool Aplica(Equipo equipo, TipoContrato contrato);
}
