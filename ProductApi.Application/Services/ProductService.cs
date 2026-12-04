using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;
using ProductApi.Domain.Entities;

namespace ProductApi.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IBlobStorageService _blobStorage;

    // Constantes para las reglas de negocio de imágenes
    private const long MaxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    // Inyección de dependencias por constructor
    public ProductService(IProductRepository repository, IBlobStorageService blobStorage)
    {
        _repository = repository;
        _blobStorage = blobStorage;
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductResponseDto?> GetByIdAsync(Guid id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        // Al hacer "new Product(...)" se ejecutan automáticamente las validaciones del Dominio
        var product = new Product(dto.Name, dto.Description, dto.Price, dto.Stock);
        await _repository.AddAsync(product);
        return MapToDto(product);
    }

    public async Task<ProductResponseDto?> UpdateAsync(Guid id, UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null) return null;

        product.Update(dto.Name, dto.Description, dto.Price, dto.Stock, dto.IsActive);
        await _repository.UpdateAsync(product);
        return MapToDto(product);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null) return false;

        // Regla del reto: eliminar la imagen asociada al eliminar un producto
        if (!string.IsNullOrEmpty(product.ImageUrl))
        {
            await _blobStorage.DeleteImageAsync(product.ImageUrl);
        }

        await _repository.DeleteAsync(product);
        return true;
    }

    public async Task<ProductResponseDto?> UploadOrReplaceImageAsync(
        Guid id, Stream fileStream, string fileName, string contentType, long fileSize)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null) return null;

        ValidateImage(fileName, contentType, fileSize);

        // Si el producto ya tenía una imagen previa, la borramos de Azure antes de subir la nueva
        if (!string.IsNullOrEmpty(product.ImageUrl))
        {
            await _blobStorage.DeleteImageAsync(product.ImageUrl);
        }

        // Generamos un nombre único para evitar colisiones en Azure Blob Storage
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var uniqueBlobName = $"{product.Id}_{Guid.NewGuid()}{extension}";

        var storedBlobName = await _blobStorage.UploadImageAsync(fileStream, uniqueBlobName, contentType);
        
        product.SetImageUrl(storedBlobName);
        await _repository.UpdateAsync(product);

        return MapToDto(product);
    }

    public async Task<(Stream Content, string ContentType)?> GetImageAsync(Guid id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null || string.IsNullOrEmpty(product.ImageUrl))
            return null;

        return await _blobStorage.DownloadImageAsync(product.ImageUrl);
    }

    private static void ValidateImage(string fileName, string contentType, long fileSize)
    {
        if (fileSize <= 0 || fileSize > MaxFileSizeInBytes)
            throw new ArgumentException("La imagen debe pesar más de 0 bytes y máximo 5 MB.");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension) || !AllowedContentTypes.Contains(contentType.ToLowerInvariant()))
            throw new ArgumentException("Únicamente se permiten imágenes en formato JPG, PNG o WebP.");
    }

    // Método auxiliar para transformar Entidad -> DTO
    private static ProductResponseDto MapToDto(Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.Stock,
        product.ImageUrl,
        product.IsActive,
        product.CreatedAt,
        product.UpdatedAt
    );
}
