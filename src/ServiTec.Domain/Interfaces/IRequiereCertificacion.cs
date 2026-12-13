using ServiTec.Domain.Entities;

namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Capacidad de equipos de alto riesgo que solo pueden ser intervenidos por técnicos con certificación vigente.
/// </summary>
public interface IRequiereCertificacion
{
    string TipoCertificacionRequerida { get; }

    bool TecnicoEstaCalificado(Tecnico tecnico, DateTime fecha);
}
