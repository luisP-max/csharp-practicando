using Moq;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;
using ProductApi.Application.Services;
using ProductApi.Domain.Entities;

namespace ProductApi.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly Mock<IBlobStorageService> _blobStorageMock;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _blobStorageMock = new Mock<IBlobStorageService>();
        _service = new ProductService(_repositoryMock.Object, _blobStorageMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WithValidDto_ShouldSaveAndReturnProduct()
    {
        // Arrange
        var dto = new CreateProductDto("Monitor 27\"", "144Hz IPS", 950000m, 8);

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.Equal("Monitor 27\"", result.Name);
        Assert.Equal(950000m, result.Price);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
    }

    [Fact]
    public async Task UploadOrReplaceImageAsync_WithInvalidFormat_ShouldThrowArgumentException()
    {
        // Arrange
        var product = new Product("Audífonos", "Bluetooth", 120000m, 15);
        _repositoryMock.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);
        using var stream = new MemoryStream([1, 2, 3]);

        // Act & Assert (intentamos subir un .gif que no está permitido)
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UploadOrReplaceImageAsync(product.Id, stream, "animacion.gif", "image/gif", 1024));
    }

    [Fact]
    public async Task UploadOrReplaceImageAsync_Exceeding5MB_ShouldThrowArgumentException()
    {
        // Arrange
        var product = new Product("Silla Ergonómica", "Negra", 600000m, 4);
        _repositoryMock.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);
        using var stream = new MemoryStream([1, 2, 3]);
        long sixMegabytes = 6 * 1024 * 1024;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.UploadOrReplaceImageAsync(product.Id, stream, "foto.jpg", "image/jpeg", sixMegabytes));
    }

    [Fact]
    public async Task UploadOrReplaceImageAsync_WithValidPng_ShouldUploadAndUpdateProduct()
    {
        // Arrange
        var product = new Product("Webcam HD", "1080p", 180000m, 20);
        _repositoryMock.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);
        _blobStorageMock
            .Setup(b => b.UploadImageAsync(It.IsAny<Stream>(), It.IsAny<string>(), "image/png"))
            .ReturnsAsync("stored-webcam.png");

        using var stream = new MemoryStream([1, 2, 3]);

        // Act
        var result = await _service.UploadOrReplaceImageAsync(product.Id, stream, "webcam.png", "image/png", 2048);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("stored-webcam.png", result.ImageUrl);
        _repositoryMock.Verify(r => r.UpdateAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductHasImage_ShouldDeleteBlobAndProduct()
    {
        // Arrange
        var product = new Product("Micrófono USB", "Condensador", 250000m, 6);
        product.SetImageUrl("mic-image.webp");
        _repositoryMock.Setup(r => r.GetByIdAsync(product.Id)).ReturnsAsync(product);

        // Act
        var deleted = await _service.DeleteAsync(product.Id);

        // Assert
        Assert.True(deleted);
        _blobStorageMock.Verify(b => b.DeleteImageAsync("mic-image.webp"), Times.Once);
        _repositoryMock.Verify(r => r.DeleteAsync(product), Times.Once);
    }
}
