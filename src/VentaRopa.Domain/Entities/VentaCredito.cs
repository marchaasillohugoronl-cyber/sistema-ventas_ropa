using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

// R13 — Ventas a crédito con cuotas y seguimiento de abonos
public class VentaCredito : BaseEntity
{
    public Guid VentaId { get; private set; }
    public Guid ClienteId { get; private set; }
    public decimal MontoTotal { get; private set; }
    public decimal MontoPagado { get; private set; }
    public decimal SaldoPendiente => MontoTotal - MontoPagado;
    public int NumeroCuotas { get; private set; }
    public decimal MontoCuota { get; private set; }
    public DateTime FechaPrimerVencimiento { get; private set; }
    public bool EstaVencido => SaldoPendiente > 0 && DateTime.UtcNow > ProximoVencimiento;
    public DateTime? ProximoVencimiento { get; private set; }

    private readonly List<AbonoCredito> _abonos = [];
    public IReadOnlyCollection<AbonoCredito> Abonos => _abonos.AsReadOnly();

    private VentaCredito() { }

    public static VentaCredito Crear(Guid ventaId, Guid clienteId, decimal monto,
        int cuotas, DateTime primerVencimiento)
    {
        var vc = new VentaCredito
        {
            VentaId = ventaId,
            ClienteId = clienteId,
            MontoTotal = monto,
            NumeroCuotas = cuotas,
            MontoCuota = Math.Round(monto / cuotas, 2),
            FechaPrimerVencimiento = primerVencimiento,
            ProximoVencimiento = primerVencimiento
        };
        return vc;
    }

    public void RegistrarAbono(decimal monto, string? metodoPago = null)
    {
        if (monto <= 0) throw new ArgumentException("Monto debe ser mayor a cero.");
        if (monto > SaldoPendiente) throw new InvalidOperationException("El abono supera el saldo.");

        _abonos.Add(AbonoCredito.Crear(Id, monto, metodoPago));
        MontoPagado += monto;

        if (SaldoPendiente > 0)
            ProximoVencimiento = ProximoVencimiento?.AddMonths(1);
        else
            ProximoVencimiento = null;

        MarcarModificado();
    }
}

public class AbonoCredito : BaseEntity
{
    public Guid VentaCreditoId { get; private set; }
    public decimal Monto { get; private set; }
    public string? MetodoPago { get; private set; }
    public DateTime FechaAbono { get; private set; }

    private AbonoCredito() { }

    internal static AbonoCredito Crear(Guid creditoId, decimal monto, string? metodoPago)
        => new() { VentaCreditoId = creditoId, Monto = monto, MetodoPago = metodoPago, FechaAbono = DateTime.UtcNow };
}
