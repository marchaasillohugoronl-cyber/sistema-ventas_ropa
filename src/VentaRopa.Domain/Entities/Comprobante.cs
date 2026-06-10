using VentaRopa.Domain.Common;
using VentaRopa.Domain.Enums;

namespace VentaRopa.Domain.Entities;

public class Comprobante : BaseEntity
{
    public Guid VentaId { get; private set; }
    public TipoComprobante Tipo { get; private set; }
    public string Serie { get; private set; } = string.Empty;
    public int Correlativo { get; private set; }
    public string NumeroCompleto => $"{Serie}-{Correlativo:D8}";
    public EstadoComprobante Estado { get; private set; }
    public string? XmlContent { get; private set; }
    public string? CdrContent { get; private set; }
    public string? HashCdr { get; private set; }
    public string? LinkSunat { get; private set; }
    public DateTime FechaEmision { get; private set; }
    public bool EsContingencia { get; private set; }

    // Nota de crédito — enlazado al comprobante original
    public Guid? ComprobanteOrigenId { get; private set; }
    public string? MotivoNotaCredito { get; private set; }

    private Comprobante() { }

    public static Comprobante Crear(Guid ventaId, TipoComprobante tipo, string serie, int correlativo,
        bool esContingencia = false)
    {
        return new Comprobante
        {
            VentaId = ventaId,
            Tipo = tipo,
            Serie = serie,
            Correlativo = correlativo,
            Estado = EstadoComprobante.Pendiente,
            FechaEmision = DateTime.UtcNow,
            EsContingencia = esContingencia
        };
    }

    public static Comprobante CrearNotaCredito(Guid ventaId, string serie, int correlativo,
        Guid comprobanteOrigenId, string motivo)
    {
        return new Comprobante
        {
            VentaId = ventaId,
            Tipo = TipoComprobante.NotaCredito,
            Serie = serie,
            Correlativo = correlativo,
            Estado = EstadoComprobante.Pendiente,
            FechaEmision = DateTime.UtcNow,
            ComprobanteOrigenId = comprobanteOrigenId,
            MotivoNotaCredito = motivo
        };
    }

    public void RegistrarRespuestaSunat(string xml, string cdr, string hash, string? link = null)
    {
        XmlContent = xml;
        CdrContent = cdr;
        HashCdr = hash;
        LinkSunat = link;
        Estado = EstadoComprobante.Aceptado;
        MarcarModificado();
    }

    public void MarcarRechazado() { Estado = EstadoComprobante.Rechazado; MarcarModificado(); }
    public void MarcarError() { Estado = EstadoComprobante.Error; MarcarModificado(); }
}
