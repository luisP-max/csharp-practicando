namespace ProductApi.Domain.Entities;

public class Product
{
    // 1. Propiedades (equivalente a los campos de tu tabla / atributos del objeto)
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public string? ImageUrl { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // 2. Constructor vacío privado (lo necesita el ORM más adelante para reconstruir objetos desde la BD)
    private Product() { }

    // 3. Constructor público (se ejecuta cuando hacemos "new Product(...)")
    public Product(string name, string? description, decimal price, int stock)
    {
        Validate(name, price, stock);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
        Stock = stock;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    // 4. Métodos de comportamiento (modifican el estado del producto de forma controlada)
    public void Update(string name, string? description, decimal price, int stock, bool isActive)
    {
        Validate(name, price, stock);

        Name = name.Trim();
        Description = description?.Trim();
        Price = price;
        Stock = stock;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetImageUrl(string? imageUrl)
    {
        ImageUrl = imageUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    // 5. Reglas de negocio (validaciones internas)
    private static void Validate(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre del producto es obligatorio.", nameof(name));

        if (price <= 0)
            throw new ArgumentException("El precio debe ser mayor que cero.", nameof(price));

        if (stock < 0)
            throw new ArgumentException("El stock no puede ser negativo.", nameof(stock));
    }
}
