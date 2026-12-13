using ServiTec.Domain.Exceptions;

namespace ServiTec.Domain.Entities;

public class Repuesto
{
    protected Repuesto()
    {
        Codigo = string.Empty;
        Nombre = string.Empty;
    }

    public Repuesto(string codigo, string nombre, decimal costoUnitario, int stockDisponible)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new DomainException("El código del repuesto es obligatorio.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainException("El nombre del repuesto es obligatorio.");
        if (costoUnitario <= 0)
            throw new DomainException("El costo unitario debe ser mayor que cero.");
        if (stockDisponible < 0)
            throw new DomainException("El stock inicial no puede ser negativo.");

        Codigo = codigo.Trim().ToUpperInvariant();
        Nombre = nombre.Trim();
        CostoUnitario = decimal.Round(costoUnitario, 2);
        StockDisponible = stockDisponible;
    }

    public int Id { get; private set; }
    public string Codigo { get; private set; }
    public string Nombre { get; private set; }
    public decimal CostoUnitario { get; private set; }
    public int StockDisponible { get; private set; }

    public void DescontarStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainException("La cantidad a descontar debe ser positiva.");
        if (cantidad > StockDisponible)
            throw new DomainException($"Stock insuficiente para el repuesto '{Nombre}'. Disponible: {StockDisponible}, solicitado: {cantidad}.");

        StockDisponible -= cantidad;
    }

    public void ReponerStock(int cantidad)
    {
        if (cantidad <= 0)
            throw new DomainException("La cantidad a reponer debe ser positiva.");

        StockDisponible += cantidad;
    }
}
