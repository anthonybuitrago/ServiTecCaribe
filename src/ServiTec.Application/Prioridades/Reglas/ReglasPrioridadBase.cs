using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;

namespace ServiTec.Application.Prioridades.Reglas;

public sealed class ReglaPlantaElectricaPremiumCritica : IReglaPrioridad
{
    public int Precedencia => 90;
    public string NombreRegla => "Planta eléctrica en hotel Premium -> Crítica";
    public PrioridadOrden PrioridadResultante => PrioridadOrden.Critica;

    public bool Aplica(Equipo equipo, TipoContrato contrato)
        => equipo is PlantaElectrica && contrato == TipoContrato.Premium;
}

public sealed class ReglaAscensorPrioridadAlta : IReglaPrioridad
{
    public int Precedencia => 70;
    public string NombreRegla => "Ascensor -> Alta";
    public PrioridadOrden PrioridadResultante => PrioridadOrden.Alta;

    public bool Aplica(Equipo equipo, TipoContrato contrato)
        => equipo is Ascensor;
}

public sealed class ReglaCamaraFrigorificaPrioridadAlta : IReglaPrioridad
{
    public int Precedencia => 65;
    public string NombreRegla => "Cámara frigorífica -> Alta";
    public PrioridadOrden PrioridadResultante => PrioridadOrden.Alta;

    public bool Aplica(Equipo equipo, TipoContrato contrato)
        => equipo is CamaraFrigorifica;
}

public sealed class ReglaHotelPremiumPrioridadAlta : IReglaPrioridad
{
    public int Precedencia => 50;
    public string NombreRegla => "Contrato Premium -> Alta";
    public PrioridadOrden PrioridadResultante => PrioridadOrden.Alta;

    public bool Aplica(Equipo equipo, TipoContrato contrato)
        => contrato == TipoContrato.Premium;
}

public sealed class ReglaGarantiaFabricaPrioridadMedia : IReglaPrioridad
{
    public int Precedencia => 30;
    public string NombreRegla => "Garantía de fábrica -> Media";
    public PrioridadOrden PrioridadResultante => PrioridadOrden.Media;

    public bool Aplica(Equipo equipo, TipoContrato contrato)
        => contrato == TipoContrato.GarantiaFabrica;
}

public sealed class ReglaPrioridadPorDefecto : IReglaPrioridad
{
    public int Precedencia => 0;
    public string NombreRegla => "Regla por defecto -> Baja";
    public PrioridadOrden PrioridadResultante => PrioridadOrden.Baja;

    public bool Aplica(Equipo equipo, TipoContrato contrato) => true;
}
