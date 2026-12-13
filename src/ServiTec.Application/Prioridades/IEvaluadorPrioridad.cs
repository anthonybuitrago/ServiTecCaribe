using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;

namespace ServiTec.Application.Prioridades;

public interface IEvaluadorPrioridad
{
    PrioridadOrden Evaluar(Equipo equipo, TipoContrato contrato);
}
