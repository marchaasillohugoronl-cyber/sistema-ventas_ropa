using FluentValidation;

namespace VentaRopa.Application.Features.Ventas.Commands.RegistrarVenta;

public class RegistrarVentaValidator : AbstractValidator<RegistrarVentaCommand>
{
    public RegistrarVentaValidator()
    {
        RuleFor(x => x.SucursalId).NotEmpty().WithMessage("La sucursal es requerida.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es requerido.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("La venta debe tener al menos un producto.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductoVarianteId).NotEmpty();
            item.RuleFor(i => i.Cantidad).GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");
            item.RuleFor(i => i.PrecioUnitario).GreaterThan(0).WithMessage("El precio debe ser mayor a cero.");
        });
        RuleFor(x => x.Pagos)
            .NotEmpty()
            .When(x => !x.EsCredito)
            .WithMessage("Debe especificar al menos un pago.");
    }
}
