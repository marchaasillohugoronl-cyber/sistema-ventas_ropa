using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

public class CierreCaja : BaseEntity
{
    public Guid SucursalId { get; private set; }
    public Guid UsuarioId { get; private set; }
    public DateTime FechaApertura { get; private set; }
    public DateTime? FechaCierre { get; private set; }
    public decimal EfectivoInicial { get; private set; }
    public decimal EfectivoEsperado { get; private set; }
    public decimal EfectivoContado { get; private set; }
    public decimal Diferencia => EfectivoContado - EfectivoEsperado;
    public bool Cuadrado => Math.Abs(Diferencia) < 0.01m;
    public bool RequiereAutorizacion { get; private set; }

    // Totales por método de pago
    public decimal TotalEfectivo { get; private set; }
    public decimal TotalTarjeta { get; private set; }
    public decimal TotalYape { get; private set; }
    public decimal TotalPlin { get; private set; }
    public decimal TotalTransferencia { get; private set; }
    public decimal TotalVentas { get; private set; }
    public int NumeroTransacciones { get; private set; }

    public string? Observaciones { get; private set; }

    private CierreCaja() { }

    public static CierreCaja Abrir(Guid sucursalId, Guid usuarioId, decimal efectivoInicial)
    {
        return new CierreCaja
        {
            SucursalId = sucursalId,
            UsuarioId = usuarioId,
            FechaApertura = DateTime.UtcNow,
            EfectivoInicial = efectivoInicial
        };
    }

    public void Cerrar(decimal efectivoContado, decimal totalEfectivo, decimal totalTarjeta,
        decimal totalYape, decimal totalPlin, decimal totalTransferencia,
        int numeroTransacciones, string? observaciones = null)
    {
        EfectivoEsperado = EfectivoInicial + totalEfectivo;
        EfectivoContado = efectivoContado;
        TotalEfectivo = totalEfectivo;
        TotalTarjeta = totalTarjeta;
        TotalYape = totalYape;
        TotalPlin = totalPlin;
        TotalTransferencia = totalTransferencia;
        TotalVentas = totalEfectivo + totalTarjeta + totalYape + totalPlin + totalTransferencia;
        NumeroTransacciones = numeroTransacciones;
        FechaCierre = DateTime.UtcNow;
        Observaciones = observaciones;
        RequiereAutorizacion = !Cuadrado;
        MarcarModificado();
    }
}
