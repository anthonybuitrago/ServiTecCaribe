using ServiTec.Domain.Entities;

namespace ServiTec.Domain.Interfaces;

/// <summary>
/// Capacidad de equipos de alto riesgo que solo pueden ser intervenidos por técnicos con certificación vigente.
/// </summary>
// TODO: [05 - BLOQUE A / ISP-LSP] INTERFAZ IRequiereCertificacion: solo Ascensor y Caldera exigen tecnico certificado vigente.
public interface IRequiereCertificacion
{
    string TipoCertificacionRequerida { get; }

    bool TecnicoEstaCalificado(Tecnico tecnico, DateTime fecha);
}
