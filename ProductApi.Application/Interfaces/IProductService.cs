using ProductApi.Application.DTOs;

namespace ProductApi.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto?> GetByIdAsync(Guid id);
    Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
    Task<ProductResponseDto?> UpdateAsync(Guid id, UpdateProductDto dto);
    Task<bool> DeleteAsync(Guid id);
    
    // Operaciones específicas de imagen requeridas por el reto
    Task<ProductResponseDto?> UploadOrReplaceImageAsync(Guid id, Stream fileStream, string fileName, string contentType, long fileSize);
    Task<(Stream Content, string ContentType)?> GetImageAsync(Guid id);
}
