using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class OrdenRepuesto
{
    protected OrdenRepuesto()
    {
    }

    public OrdenRepuesto(int ordenTrabajoId, Repuesto repuesto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(repuesto);
        if (cantidad <= 0)
            throw new DomainException("La cantidad de repuestos debe ser mayor que cero.");

        OrdenTrabajoId = ordenTrabajoId;
        RepuestoId = repuesto.Id;
        Repuesto = repuesto;
        Cantidad = cantidad;
        CostoUnitarioAplicado = repuesto.CostoUnitario;
    }

    public int Id { get; private set; }
    public int OrdenTrabajoId { get; private set; }
    public OrdenTrabajo OrdenTrabajo { get; private set; } = null!;
    public int RepuestoId { get; private set; }
    public Repuesto Repuesto { get; private set; } = null!;
    public int Cantidad { get; private set; }
    public decimal CostoUnitarioAplicado { get; private set; }

    public void IncrementarCantidad(int adicional)
    {
        if (adicional <= 0)
            throw new DomainException("La cantidad adicional debe ser positiva.");

        Cantidad += adicional;
    }
}
