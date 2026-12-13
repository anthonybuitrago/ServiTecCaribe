namespace ServiTec.Application.Observadores;

public sealed record RepuestoConsumidoItem(
    int RepuestoId,
    string CodigoRepuesto,
    string NombreRepuesto,
    int Cantidad,
    decimal CostoUnitario);

public sealed record OrdenCerradaEvento(
    int OrdenId,
    string CodigoOrden,
    int HotelId,
    string HotelNombre,
    string HotelCorreo,
    string EquipoResumen,
    decimal HorasTrabajadas,
    DateTime FechaCierre,
    IReadOnlyList<RepuestoConsumidoItem> RepuestosUsados);
