using ServiTec.Application.DTOs;
using ServiTec.Domain.Entities;
using ServiTec.Domain.Entities.Equipos;
using ServiTec.Domain.Interfaces;

namespace ServiTec.Infrastructure.Services;

internal static class DtoMapper
{
    public static EquipoDto ToDto(Equipo e, DateTime fechaReferencia)
    {
        ITrasladable? trasladable = e as ITrasladable;
        IRegistraTemperatura? temp = e as IRegistraTemperatura;
        IRequiereCertificacion? cert = e as IRequiereCertificacion;

        return new EquipoDto(
            Id: e.Id,
            HotelId: e.HotelId,
            HotelNombre: e.Hotel.Nombre,
            HotelContrato: e.Hotel.TipoContrato,
            TipoEquipo: e.NombreTipo,
            NumeroSerie: e.NumeroSerie,
            Marca: e.Marca,
            UbicacionEnHotel: e.UbicacionEnHotel,
            FechaInstalacion: e.FechaInstalacion,
            UltimoMantenimiento: e.UltimoMantenimiento,
            ProximoMantenimiento: e.CalcularProximoMantenimiento(fechaReferencia),
            ResumenTecnico: e.ObtenerResumenTecnico(),
            EsTrasladable: trasladable is not null,
            EnTaller: trasladable?.EnTaller ?? false,
            FechaIngresoTaller: trasladable?.FechaIngresoTaller,
            MotivoTraslado: trasladable?.MotivoTraslado,
            RegistraTemperatura: temp is not null,
            UltimaTemperaturaC: temp?.UltimaTemperaturaRegistradaC,
            RequiereCertificacion: cert is not null,
            CertificacionRequerida: cert?.TipoCertificacionRequerida);
    }

    public static OrdenTrabajoDto ToDto(OrdenTrabajo o, DateTime fechaCorte)
    {
        var repuestos = o.RepuestosUsados
            .Select(r => new OrdenRepuestoDto(
                r.RepuestoId,
                r.Repuesto.Codigo,
                r.Repuesto.Nombre,
                r.Cantidad,
                r.CostoUnitarioAplicado,
                r.Cantidad * r.CostoUnitarioAplicado))
            .ToList();

        return new OrdenTrabajoDto(
            Id: o.Id,
            Codigo: o.Codigo,
            EquipoId: o.EquipoId,
            EquipoSerie: o.Equipo.NumeroSerie,
            EquipoTipo: o.Equipo.NombreTipo,
            EquipoResumen: o.Equipo.ObtenerResumenTecnico(),
            HotelId: o.Equipo.HotelId,
            HotelNombre: o.Equipo.Hotel.Nombre,
            HotelContrato: o.Equipo.Hotel.TipoContrato,
            TecnicoAsignadoId: o.TecnicoAsignadoId,
            TecnicoNombre: o.TecnicoAsignado?.NombreCompleto,
            DescripcionFalla: o.DescripcionFalla,
            Estado: o.Estado,
            Prioridad: o.Prioridad,
            FechaCreacion: o.FechaCreacion,
            FechaLimite: o.FechaLimite,
            FechaAsignacion: o.FechaAsignacion,
            FechaInicio: o.FechaInicio,
            FechaCierre: o.FechaCierre,
            HorasTrabajadas: o.HorasTrabajadas,
            TemperaturaRegistradaEnVisitaC: o.TemperaturaRegistradaEnVisitaC,
            ObservacionesCierre: o.ObservacionesCierre,
            EstaVencida: o.EstaVencida(fechaCorte),
            EquipoRegistraTemperatura: o.Equipo is IRegistraTemperatura,
            EquipoRequiereCertificacion: o.Equipo is IRequiereCertificacion,
            RepuestosUsados: repuestos);
    }
}
