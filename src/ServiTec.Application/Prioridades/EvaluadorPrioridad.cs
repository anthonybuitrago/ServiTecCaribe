using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;

namespace ServiTec.Application.Prioridades;

/// <summary>
/// Contexto del patrón Strategy que evalúa reglas ordenadas por precedencia sin condicionales rígidos.
/// </summary>
// TODO: [14 - BLOQUE B/C] PATRON STRATEGY: EvaluadorPrioridad evalua reglas por Precedencia sin switch gigante.
public class EvaluadorPrioridad : IEvaluadorPrioridad
{
    private readonly IReadOnlyList<IReglaPrioridad> _reglasOrdenadas;

    public EvaluadorPrioridad(IEnumerable<IReglaPrioridad> reglas)
    {
        ArgumentNullException.ThrowIfNull(reglas);
        _reglasOrdenadas = reglas
            .OrderByDescending(r => r.Precedencia)
            .ToList();
    }

    public PrioridadOrden Evaluar(Equipo equipo, TipoContrato contrato)
    {
        ArgumentNullException.ThrowIfNull(equipo);

        foreach (IReglaPrioridad regla in _reglasOrdenadas)
        {
            if (regla.Aplica(equipo, contrato))
                return regla.PrioridadResultante;
        }

        return PrioridadOrden.Baja;
    }
}
