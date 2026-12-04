namespace ProductApi.Application.DTOs;

// Lo que nos envía el cliente al crear un producto
public record CreateProductDto(
    string Name,
    string? Description,
    decimal Price,
    int Stock
);

// Lo que nos envía el cliente al actualizar un producto
public record UpdateProductDto(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    bool IsActive
);

// Lo que devolvemos al cliente como respuesta JSON
public record ProductResponseDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? ImageUrl,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
