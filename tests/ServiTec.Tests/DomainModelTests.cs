using ServiTec.Domain.Entities;
using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Enums;
using ServiTec.Domain.Exceptions;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Tests;

public class DomainModelTests
{
    [Fact]
    public void Equipos_SegregacionInterfaces_NingunEquipoHeredaCapacidadQueNoTiene()
    {
        DateTime hoy = DateTime.Today;
        var ac = new AireAcondicionado(1, "AC-1", "Carrier", "Lobby", hoy, 48000, "R-410A");
        var caldera = new Caldera(1, "CAL-1", "Fulton", "Máquinas", hoy, 12, 1000);
        var ascensor = new Ascensor(1, "ASC-1", "Otis", "Torre", hoy, 12, 1000);
        var camara = new CamaraFrigorifica(1, "CAM-1", "Bitzer", "Cocina", hoy, -5, 2);
        var planta = new PlantaElectrica(1, "PLA-1", "CAT", "Subestación", hoy, 500, 100);

        Assert.True(ac is ITrasladable);
        Assert.False(ascensor is ITrasladable);
        Assert.False(planta is ITrasladable);

        Assert.True(camara is IRegistraTemperatura);
        Assert.False(ac is IRegistraTemperatura);

        Assert.True(caldera is IRequiereCertificacion);
        Assert.True(ascensor is IRequiereCertificacion);
        Assert.False(planta is IRequiereCertificacion);
    }

    [Fact]
    public void CalcularProximoMantenimiento_PolimorficoPorTipoYAtributos()
    {
        DateTime baseDate = new(2026, 1, 1);

        var acGrande = new AireAcondicionado(1, "AC-1", "Carrier", "Lobby", baseDate, 48000, "R-410A");
        var acPequeno = new AireAcondicionado(1, "AC-2", "Trane", "Suite", baseDate, 18000, "R-32");
        var ascensorAlto = new Ascensor(1, "ASC-1", "Otis", "Torre", baseDate, 14, 1000);
        var plantaAltaPotencia = new PlantaElectrica(1, "PLA-1", "CAT", "Patio", baseDate, 400, 200);
        var camara = new CamaraFrigorifica(1, "CAM-1", "Bitzer", "Cocina", baseDate, -4, 2);

        Assert.Equal(baseDate.AddDays(90), acGrande.CalcularProximoMantenimiento());
        Assert.Equal(baseDate.AddDays(120), acPequeno.CalcularProximoMantenimiento());
        Assert.Equal(baseDate.AddDays(15), ascensorAlto.CalcularProximoMantenimiento());
        Assert.Equal(baseDate.AddDays(90), plantaAltaPotencia.CalcularProximoMantenimiento());
        Assert.Equal(baseDate.AddDays(45), camara.CalcularProximoMantenimiento());

        camara.RegistrarTemperatura(8.5, baseDate.AddDays(10));
        Assert.Equal(baseDate.AddDays(7), camara.CalcularProximoMantenimiento());
        Assert.Equal(baseDate.AddDays(17), camara.CalcularProximoMantenimiento(baseDate.AddDays(10)));
    }

    [Fact]
    public void ValidacionesEncapsulamiento_RechazanDatosInvalidos()
    {
        Assert.Throws<DomainException>(() =>
            new Hotel("", "Punta Cana", "test@hotel.do", "809-555-0000", TipoContrato.Basico));

        Assert.Throws<DomainException>(() =>
            new Hotel("Hotel", "Punta Cana", "correo-invalido", "809-555-0000", TipoContrato.Basico));

        Assert.Throws<DomainException>(() =>
            new AireAcondicionado(1, "AC-FUT", "LG", "Lobby", DateTime.Today.AddDays(2), 24000, "R-32"));

        Assert.Throws<DomainException>(() =>
            new CamaraFrigorifica(1, "CAM-ERR", "Bitzer", "Cocina", DateTime.Today, 5, 2));

        var repuesto = new Repuesto("R-1", "Filtro", 25m, 3);
        Assert.Throws<DomainException>(() => repuesto.DescontarStock(5));
    }

    [Fact]
    public void OrdenTrabajo_AscensorExigeCertificacionVigenteYCamaraExigeTemperaturaAlCerrar()
    {
        DateTime hoy = DateTime.Today;
        var ascensor = new Ascensor(1, "ASC-9", "Otis", "Torre", hoy.AddMonths(-6), 10, 900);
        var tecnicoSinCert = new Tecnico("Luis", "General", "809-000-0001");
        var tecnicoCertVencida = new Tecnico("Pedro", "Ascensores", "809-000-0002");
        tecnicoCertVencida.AgregarCertificacion(Ascensor.CertificacionAscensores, hoy.AddYears(-2), hoy.AddDays(-1));

        var tecnicoValido = new Tecnico("Mateo", "Ascensores", "809-000-0003");
        tecnicoValido.AgregarCertificacion(Ascensor.CertificacionAscensores, hoy.AddMonths(-6), hoy.AddMonths(6));

        var ordenAsc = new OrdenTrabajo("OT-1", ascensor, "Ruido en puerta", PrioridadOrden.Alta, hoy, hoy.AddDays(2));

        Assert.Throws<DomainException>(() => ordenAsc.AsignarTecnico(tecnicoSinCert, hoy));
        Assert.Throws<DomainException>(() => ordenAsc.AsignarTecnico(tecnicoCertVencida, hoy));

        ordenAsc.AsignarTecnico(tecnicoValido, hoy);
        Assert.Equal(EstadoOrden.Asignada, ordenAsc.Estado);

        var camara = new CamaraFrigorifica(1, "CAM-9", "Bitzer", "Cocina", hoy.AddMonths(-6), -4, 2);
        var ordenCam = new OrdenTrabajo("OT-2", camara, "Revisión", PrioridadOrden.Alta, hoy, hoy.AddDays(2));
        ordenCam.AsignarTecnico(tecnicoSinCert, hoy);
        ordenCam.IniciarTrabajo(hoy);

        // No puede cerrar sin registrar temperatura en cámara frigorífica
        Assert.Throws<DomainException>(() => ordenCam.Cerrar(2m, "Revisada", hoy));

        ordenCam.RegistrarTemperaturaVisita(-1.0, hoy);
        ordenCam.Cerrar(2m, "Revisada y en rango", hoy);
        Assert.Equal(EstadoOrden.Cerrada, ordenCam.Estado);
    }
}
