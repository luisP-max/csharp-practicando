using ProductApi.Domain.Entities;

namespace ProductApi.Tests.Domain;

public class ProductDomainTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateActiveProduct()
    {
        // Arrange & Act
        var product = new Product("Laptop Gamer", "RTX 4060", 4500000m, 10);

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Laptop Gamer", product.Name);
        Assert.Equal(4500000m, product.Price);
        Assert.Equal(10, product.Stock);
        Assert.True(product.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyName_ShouldThrowArgumentException(string invalidName)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Product(invalidName, "Descripción", 10000m, 5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-500)]
    public void Constructor_WithZeroOrNegativePrice_ShouldThrowArgumentException(decimal invalidPrice)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Product("Teclado Mecánico", "RGB", invalidPrice, 5));
    }

    [Fact]
    public void Constructor_WithNegativeStock_ShouldThrowArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Product("Mouse", "Inalámbrico", 50000m, -1));
    }
}
