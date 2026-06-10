using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

public class Categoria : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }

    private readonly List<Producto> _productos = [];
    public IReadOnlyCollection<Producto> Productos => _productos.AsReadOnly();

    private Categoria() { }

    public static Categoria Crear(string nombre, string? descripcion = null)
        => new() { Nombre = nombre, Descripcion = descripcion };
}
