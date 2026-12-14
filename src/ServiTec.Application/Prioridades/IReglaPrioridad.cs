using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;

namespace ServiTec.Application.Prioridades;

/// <summary>
/// Estrategia individual para determinar la prioridad de una orden de trabajo.
/// </summary>
// TODO: [13 - BLOQUE B/C] PATRON STRATEGY + OCP: interfaz IReglaPrioridad para agregar reglas de prioridad sin modificar codigo existente.
public interface IReglaPrioridad
{
    int Precedencia { get; }
    string NombreRegla { get; }
    PrioridadOrden PrioridadResultante { get; }

    bool Aplica(Equipo equipo, TipoContrato contrato);
}
