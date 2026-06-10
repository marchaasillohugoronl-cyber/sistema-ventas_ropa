using VentaRopa.Domain.Common;

namespace VentaRopa.Domain.Entities;

public class Producto : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public string? Marca { get; private set; }
    public string? Temporada { get; private set; }
    public string? Coleccion { get; private set; }
    public Guid CategoriaId { get; private set; }
    public Categoria? Categoria { get; private set; }

    private readonly List<ProductoVariante> _variantes = [];
    public IReadOnlyCollection<ProductoVariante> Variantes => _variantes.AsReadOnly();

    private Producto() { }

    public static Producto Crear(string nombre, Guid categoriaId, string? descripcion = null,
        string? marca = null, string? temporada = null, string? coleccion = null)
    {
        return new Producto
        {
            Nombre = nombre,
            CategoriaId = categoriaId,
            Descripcion = descripcion,
            Marca = marca,
            Temporada = temporada,
            Coleccion = coleccion
        };
    }

    public ProductoVariante AgregarVariante(string talla, string color,
        decimal precioVenta, decimal costoInicial, int stockMinimo = 3)
    {
        var variante = ProductoVariante.Crear(Id, talla, color, precioVenta, costoInicial, stockMinimo);
        _variantes.Add(variante);
        return variante;
    }

    public void Actualizar(string nombre, string? descripcion, string? marca,
        string? temporada, string? coleccion)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        Marca = marca;
        Temporada = temporada;
        Coleccion = coleccion;
        MarcarModificado();
    }
}
